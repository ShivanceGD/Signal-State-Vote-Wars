"""Build the voice-line manifest from the Ink story.

Each spoken line ("Name: text") gets a key = sha1(norm(speaker) + "|" + norm(text))[:12],
where norm keeps only lowercase a-z and 0-9. StoryAudio computes the same key at runtime
(VoiceKey.For), so clips are found without line IDs in the Ink files.
Lines with {dynamic} text are skipped (they change at runtime).
Usage: python -I Tools/audio/vo_manifest.py  ->  Tools/audio/vo_manifest.json
"""
import glob, hashlib, json, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
INK = os.path.join(ROOT, "Assets", "_Game", "Narrative", "Ink")

# Speaker -> voice (minor roles share a voice). Speakers not listed are not voiced.
VOICE = {
    "Wren": "Wren", "Amos": "Amos", "Whisper": "Whisper", "Pell": "Pell", "Lena": "Lena",
    "Hale": "Hale", "Radio": "Hale", "Rosa": "Rosa", "Doran": "Doran", "Finch": "Finch",
    "Ibbot": "Ibbot", "Marr": "Marr", "Varro": "Varro", "Tobias": "Tobias", "Archivist": "Archivist",
    "Officer": "Officer", "Guard": "Officer", "Dockhand": "Dockhand", "Clerk": "Dockhand",
}

def norm(s):
    return re.sub(r"[^a-z0-9]", "", s.lower())

def key(speaker, text):
    return hashlib.sha1((norm(speaker) + "|" + norm(text)).encode("utf-8")).hexdigest()[:12]

def lines():
    seen = {}
    for path in sorted(glob.glob(os.path.join(INK, "*.ink"))):
        for raw in open(path, encoding="utf-8"):
            l = raw.strip()
            if not l or l.startswith(("//", "=", "-", "*", "+", "~", "{", "INCLUDE", "VAR", "EXTERNAL", "CONST", "#", "TODO")):
                continue
            l = re.sub(r"\s*#.*$", "", l).strip()
            l = l.replace("<>", "").strip()
            m = re.match(r"^([A-Z][A-Za-z']{1,20}(?: [A-Z][A-Za-z']+){0,2}): (.+)$", l)
            if not m or "{" in m.group(2):
                continue
            speaker, text = m.group(1), m.group(2).strip()
            if speaker not in VOICE:
                continue
            k = key(speaker, text)
            if k not in seen:
                seen[k] = {"key": k, "speaker": speaker, "voice": VOICE[speaker], "text": text, "file": os.path.basename(path)}
    return list(seen.values())

if __name__ == "__main__":
    data = lines()
    out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "vo_manifest.json")
    json.dump(data, open(out, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    by = {}
    for d in data: by.setdefault(d["voice"], [0, 0]); by[d["voice"]][0] += 1; by[d["voice"]][1] += len(d["text"])
    for v, (n, c) in sorted(by.items(), key=lambda x: -x[1][1]): print(v, n, c)
    print("lines", len(data), "chars", sum(len(d["text"]) for d in data))
