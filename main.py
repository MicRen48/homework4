import argparse
import csv
import sys


def parse_args():
    parser = argparse.ArgumentParser(description="Load MalwareBazaar dataset with range and filter support")
    parser.add_argument("--input", required=True, help="Path to CSV dataset")
    parser.add_argument("--start", type=int, required=True, help="Start record index (1-based)")
    parser.add_argument("--end", type=int, required=True, help="End record index (inclusive, 1-based)")
    parser.add_argument("--filter", dest="file_type", help="Optional file type filter (e.g. exe)")
    return parser.parse_args()


def validate_range(start, end):
    if start < 1:
        raise ValueError("Start index must be >= 1")
    if end < start:
        raise ValueError("End index must be >= start")


def load_data(path, start, end, file_type=None):
    validate_range(start, end)
    results = []
    matched = 0
    with open(path, newline='', encoding='utf-8', errors='ignore') as csvfile:
        reader = csv.DictReader(csvfile)
        for idx, row in enumerate(reader, start=1):
            if idx < start:
                continue
            if idx > end:
                break

            if file_type:
                file_type_value = row.get('file_type') or row.get('type') or row.get('file_type')
                if file_type_value is None:
                    continue
                if file_type_value.lower() != file_type.lower():
                    continue

            results.append(row)
            matched += 1
    return results, matched


def main():
    args = parse_args()
    try:
        records, matched = load_data(args.input, args.start, args.end, args.file_type)
        print(f"Loaded {len(records)} records")
        print(f"Matched records: {matched}")
        if records:
            print("Sample record:")
            print(records[0])
        return 0
    except Exception as exc:
        print(f"Error: {exc}", file=sys.stderr)
        return 1


if __name__ == '__main__':
    sys.exit(main())
