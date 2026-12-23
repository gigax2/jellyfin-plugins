#!/usr/bin/env python3
"""Adds a released zip to the catalog, manifest.json: add-version.py <plugin> <version> <zip> <download url>"""
import datetime
import hashlib
import json
import pathlib
import sys

plugin, version, zip_path, url = sys.argv[1:]
path = pathlib.Path(__file__).with_name("manifest.json")
manifest = json.loads(path.read_text())
# The folder of a plugin is its name in lower case with dashes.
entry = next(p for p in manifest if p["name"].lower().replace(" ", "-") == plugin)
entry["versions"] = [v for v in entry["versions"] if v["version"] != version]
entry["versions"].insert(0, {
    "version": version,
    "changelog": url.replace("/releases/download/", "/releases/tag/").rsplit("/", 1)[0],
    "targetAbi": "12.4.0.0",
    "sourceUrl": url,
    "checksum": hashlib.md5(pathlib.Path(zip_path).read_bytes()).hexdigest(),
    "timestamp": datetime.datetime.now(datetime.timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
})
path.write_text(json.dumps(manifest, indent=2) + "\n")
