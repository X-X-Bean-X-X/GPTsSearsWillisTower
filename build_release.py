"""Rebuild the native asset package from the tracked native source files."""
from pathlib import Path
import base64
import hashlib
import json
import zipfile

root = Path(__file__).resolve().parent
manifest = json.loads((root / 'package-index.json').read_text())
output = root / 'dist' / manifest['package']
output.parent.mkdir(exist_ok=True)
with zipfile.ZipFile(output, 'w', compression=zipfile.ZIP_STORED) as archive:
    archive.comment = base64.b64decode(manifest['comment'])
    for item in manifest['members']:
        path = root / manifest.get('source_directory', 'native') / item['name']
        assert path.resolve().is_relative_to((root / manifest.get('source_directory', 'native')).resolve())
        blob = path.read_bytes()
        assert hashlib.sha256(blob).hexdigest() == item['sha256'], item['name']
        entry = zipfile.ZipInfo(item['name'], tuple(item['date_time']))
        for key in ('compress_type', 'create_system', 'create_version', 'extract_version',
                    'internal_attr', 'external_attr', 'flag_bits'):
            setattr(entry, key, item[key])
        entry.comment = base64.b64decode(item['comment'])
        entry.extra = base64.b64decode(item['extra'])
        archive.writestr(entry, blob)
with zipfile.ZipFile(output) as archive:
    assert archive.testzip() is None
    assert all(item.compress_type == zipfile.ZIP_STORED for item in archive.infolist())
with output.open('rb') as handle:
    actual = hashlib.file_digest(handle, 'sha256').hexdigest()
assert actual == manifest['sha256'], (actual, manifest['sha256'])
Path(str(output)+'.cid').write_text(manifest['cid'])
print(json.dumps(dict(package=str(output), sha256=actual, byteIdentical=True)))
