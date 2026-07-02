import os
import tempfile
import csv
import pytest
from main import load_data, validate_range


SAMPLE_ROWS = [
    {'id': '1', 'file_type': 'exe', 'name': 'malware1'},
    {'id': '2', 'file_type': 'dll', 'name': 'malware2'},
    {'id': '3', 'file_type': 'exe', 'name': 'malware3'},
    {'id': '4', 'file_type': 'pdf', 'name': 'malware4'},
]


def write_sample_csv(path):
    with open(path, 'w', newline='', encoding='utf-8') as csvfile:
        writer = csv.DictWriter(csvfile, fieldnames=SAMPLE_ROWS[0].keys())
        writer.writeheader()
        for row in SAMPLE_ROWS:
            writer.writerow(row)


def test_validate_range_ok():
    validate_range(1, 4)


def test_validate_range_bad_start():
    with pytest.raises(ValueError):
        validate_range(0, 4)


def test_validate_range_bad_end():
    with pytest.raises(ValueError):
        validate_range(3, 2)


def test_load_range_only(tmp_path):
    path = tmp_path / 'sample.csv'
    write_sample_csv(path)
    results, matched = load_data(str(path), 2, 3)
    assert matched == 2
    assert len(results) == 2
    assert results[0]['id'] == '2'
    assert results[1]['id'] == '3'


def test_load_filter_exe(tmp_path):
    path = tmp_path / 'sample.csv'
    write_sample_csv(path)
    results, matched = load_data(str(path), 1, 4, 'exe')
    assert matched == 2
    assert len(results) == 2
    assert all(row['file_type'] == 'exe' for row in results)


def test_load_filter_unknown(tmp_path):
    path = tmp_path / 'sample.csv'
    write_sample_csv(path)
    results, matched = load_data(str(path), 1, 4, 'xyz')
    assert matched == 0
    assert len(results) == 0


def test_load_combined(tmp_path):
    path = tmp_path / 'sample.csv'
    write_sample_csv(path)
    results, matched = load_data(str(path), 2, 4, 'exe')
    assert matched == 1
    assert len(results) == 1
    assert results[0]['id'] == '3'
