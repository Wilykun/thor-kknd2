#!/bin/bash
# Builds dist/ThorKKND2.apk on a plain Linux host / CI runner (no Docker).
# Same steps as thor/build-in-docker.sh, but with local paths and a locally
# generated signing key when the author's key is not available.
# Needs: .NET 10 SDK + android workload, Android SDK (platform 36, build-tools 36),
# Android NDK ($ANDROID_NDK_HOME), JDK 21, cmake + ninja, python3, keytool.
set -euo pipefail
export TAR_OPTIONS=--no-same-owner
# small /tmp (CI/VM) breaks JVM shared-memory files
[ -n "${TMPDIR:-}" ] && export _JAVA_OPTIONS="-Djava.io.tmpdir=$TMPDIR"
SRC="$(cd "$(dirname "$0")/.." && pwd)"; A=$SRC/thor/android
OUT=${OUT:-$SRC/dist}; mkdir -p "$OUT"
: "${ANDROID_NDK_HOME:?set ANDROID_NDK_HOME to the Android NDK directory}"
export ANDROID_HOME=${ANDROID_HOME:-${ANDROID_SDK_ROOT:-}}
[ -n "$ANDROID_HOME" ] || { echo "set ANDROID_HOME (or ANDROID_SDK_ROOT)"; exit 1; }

[ -d "$SRC/engine/OpenRA.Game" ] || (cd "$SRC" && ./fetch-engine.sh && sh thor/apply-engine-patches.sh)

WORK=${NATIVE_WORK:-$SRC/.native-work} OUT=$A/native-out bash $SRC/thor/native/build-native.sh
CC=$ANDROID_NDK_HOME/toolchains/llvm/prebuilt/linux-x86_64/bin/aarch64-linux-android26-clang
$CC -O2 -fPIC -shared -Wl,-soname,libmain.so -o $A/native-out/libmain.so $A/native/main.c

# engine + mod assemblies (net6.0 IL, loaded by MonoVM on Android)
cd $SRC
dotnet build OpenRA.Mods.OpenKrush -c Release -nologo -v q -p:TreatWarningsAsErrors=false
dotnet build engine/OpenRA.Platforms.Default -c Release -nologo -v q -p:TreatWarningsAsErrors=false

# game data (no original game files: those are imported on the device)
mkdir -p $A/assets-out && rm -f $A/assets-out/data.zip
SRC=$SRC python3 - <<'PY'
import os, zipfile
src=os.environ['SRC']; z=zipfile.ZipFile(src+'/thor/android/assets-out/data.zip','w',zipfile.ZIP_DEFLATED)
def add(path, arc):
    if os.path.isfile(path): z.write(path, arc); return
    for r,_,fs in os.walk(path):
        for f in fs: z.write(os.path.join(r,f), os.path.join(arc, os.path.relpath(os.path.join(r,f), path)))
for p in ['glsl','lua','mods/common','mods/modcontent','global mix database.dat','VERSION','AUTHORS','COPYING']:
    add(f'{src}/engine/{p}', 'engine/'+p)
for m in os.listdir(f'{src}/mods'):
    if m != 'openkrush_gen1': add(f'{src}/mods/{m}', 'mods/'+m)  # gen1 (KKND1) is not shipped
z.close()
PY

# signing: releases MUST use the persistent keystore (GitHub Actions secret
# ANDROID_KEYSTORE_BASE64 + ANDROID_KEYSTORE_PASSWORD) so every APK has the
# same signature and can install over the previous version. A throwaway key
# is only generated for local test builds when REQUIRE_KEYSTORE is unset.
KEYSTORE=${KEYSTORE:-$OUT/ci-signing.jks}; KEYPASS=${KEYPASS:-thorkknd2-ci}
if [ -n "${REQUIRE_KEYSTORE:-}" ] && [ ! -f "$KEYSTORE" ]; then
  echo "ERROR: REQUIRE_KEYSTORE set but keystore not found: $KEYSTORE" >&2; exit 1
fi
if [ ! -f "$KEYSTORE" ]; then
  keytool -genkeypair -keystore "$KEYSTORE" -alias thorkknd2 -keyalg RSA -keysize 2048 \
    -validity 10000 -storepass "$KEYPASS" -keypass "$KEYPASS" \
    -dname "CN=KKND2 Thor CI, O=Wilykun fork, C=ID" >/dev/null
fi

cd $A && rm -rf obj bin  # incremental .NET Android builds left stale JNI registrations
dotnet publish -c Release -nologo -v q -p:AndroidSdkDirectory="$ANDROID_HOME" ${JAVA_HOME:+-p:JavaSdkDirectory="$JAVA_HOME"} -p:AndroidKeyStore=true -p:AndroidSigningKeyStore="$KEYSTORE" \
  -p:AndroidSigningKeyAlias=thorkknd2 -p:AndroidSigningKeyPass="$KEYPASS" -p:AndroidSigningStorePass="$KEYPASS" -o "$OUT/publish"
cp "$OUT"/publish/*-Signed.apk "$OUT/ThorKKND2.apk"
ls -la "$OUT/ThorKKND2.apk"
