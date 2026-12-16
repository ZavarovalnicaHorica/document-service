import base64
import struct
import zlib

def png_chunk(chunk_type: bytes, data: bytes) -> bytes:
    chunk = chunk_type + data
    return struct.pack(">I", len(data)) + chunk + struct.pack(">I", zlib.crc32(chunk) & 0xFFFFFFFF)

def make_png(width: int, height: int, bg: tuple[int, int, int], accent: tuple[int, int, int]) -> bytes:
    """Generates a valid 24-bit RGB PNG image with a clean border and center badge."""
    raw = bytearray()
    for y in range(height):
        raw.append(0)  # Filter type 0 (None)
        for x in range(width):
            is_border = x < 10 or x >= width - 10 or y < 10 or y >= height - 10
            is_box = (width // 4 <= x < 3 * width // 4) and (height // 4 <= y < 3 * height // 4)
            is_stripe = abs(x - y) < 8
            r, g, b = accent if (is_border or is_box or is_stripe) else bg
            raw.extend((r, g, b))
    ihdr = struct.pack(">IIBBBBB", width, height, 8, 2, 0, 0, 0)
    idat = zlib.compress(bytes(raw), 9)
    return b"\x89PNG\r\n\x1a\n" + png_chunk(b"IHDR", ihdr) + png_chunk(b"IDAT", idat) + png_chunk(b"IEND", b"")

def make_pdf(title: str, lines: list[str]) -> bytes:
    """Generates a valid PDF 1.4 document with exact xref byte offsets."""
    def esc(s: str) -> str:
        return s.replace("\\", "\\\\").replace("(", "\\(").replace(")", "\\)")

    content_lines = ["BT", "/F1 16 Tf", "50 780 Td", f"({esc(title)}) Tj", "/F1 11 Tf", "0 -28 Td"]
    for line in lines:
        content_lines.append(f"({esc(line)}) Tj")
        content_lines.append("0 -18 Td")
    content_lines.append("ET")
    stream_bytes = "\n".join(content_lines).encode("latin-1")

    objs = [
        b"1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n",
        b"2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n",
        b"3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>\nendobj\n",
        f"4 0 obj\n<< /Length {len(stream_bytes)} >>\nstream\n".encode("latin-1") + stream_bytes + b"\nendstream\nendobj\n",
        b"5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\nendobj\n",
    ]

    pdf = bytearray(b"%PDF-1.4\n")
    offsets = [0]
    for obj in objs:
        offsets.append(len(pdf))
        pdf.extend(obj)

    xref_offset = len(pdf)
    pdf.extend(f"xref\n0 {len(objs) + 1}\n0000000000 65535 f \n".encode("latin-1"))
    for off in offsets[1:]:
        pdf.extend(f"{off:010d} 00000 n \n".encode("latin-1"))
    pdf.extend(f"trailer\n<< /Size {len(objs) + 1} /Root 1 0 R >>\nstartxref\n{xref_offset}\n%%EOF\n".encode("latin-1"))
    return bytes(pdf)

# 12 documents matching claim_documents.document_id in claims_staging
docs = [
    ("d0000000-0000-0000-0000-000000000001", "CLM-1001", "mirror-invoice-clm-1001.pdf", "application/pdf",
     "40000000-0000-0000-0000-000000000001", "10 days",
     make_pdf("Zavarovalnica Horica - Repair Invoice", ["Claim: CLM-1001", "Policy: POL-CAR-1001", "Item: Passenger side mirror replacement", "Total: 250.00 EUR"])),

    ("d0000000-0000-0000-0000-000000000002", "CLM-1002", "bumper-quote-clm-1002.pdf", "application/pdf",
     "40000000-0000-0000-0000-000000000002", "7 days",
     make_pdf("Auto Body Shop Quote", ["Claim: CLM-1002", "Policy: POL-CAR-1002", "Rear bumper + taillight assembly", "Estimate: 1450.00 EUR"])),

    ("d0000000-0000-0000-0000-000000000003", "CLM-1002", "bumper-damage-photo-clm-1002.png", "image/png",
     "40000000-0000-0000-0000-000000000002", "7 days",
     make_png(320, 200, (235, 240, 245), (200, 50, 50))),

    ("d0000000-0000-0000-0000-000000000004", "CLM-1003", "plumber-report-clm-1003.pdf", "application/pdf",
     "40000000-0000-0000-0000-000000000003", "6 days",
     make_pdf("Plumbing Inspection Report", ["Claim: CLM-1003", "Policy: POL-HOME-1003", "Burst kitchen supply pipe + floor damage", "Estimate: 3200.00 EUR"])),

    ("d0000000-0000-0000-0000-000000000005", "CLM-1004", "clothing-receipts-clm-1004.pdf", "application/pdf",
     "40000000-0000-0000-0000-000000000004", "5 days",
     make_pdf("Emergency Travel Purchases", ["Claim: CLM-1004", "Policy: POL-TRAVEL-1004", "Essential clothing while luggage delayed", "Total: 480.00 EUR"])),

    ("d0000000-0000-0000-0000-000000000006", "CLM-1005", "dental-invoice-clm-1005.pdf", "application/pdf",
     "40000000-0000-0000-0000-000000000005", "2 days",
     make_pdf("Emergency Dental Clinic Receipt", ["Claim: CLM-1005", "Policy: POL-HEALTH-1005", "Urgent dental filling abroad", "Total: 190.00 EUR"])),

    ("d0000000-0000-0000-0000-000000000007", "CLM-1006", "windshield-estimate-clm-1006.pdf", "application/pdf",
     "40000000-0000-0000-0000-000000000006", "1 day",
     make_pdf("Glass Repair Estimate", ["Claim: CLM-1006", "Policy: POL-CAR-1006", "Acoustic front windshield replacement", "Total: 890.00 EUR"])),

    ("d0000000-0000-0000-0000-000000000008", "CLM-1006", "windshield-crack-photo-clm-1006.png", "image/png",
     "40000000-0000-0000-0000-000000000006", "1 day",
     make_png(320, 200, (220, 235, 248), (40, 110, 190))),

    ("d0000000-0000-0000-0000-000000000009", "CLM-1007", "roof-repair-invoice-clm-1007.pdf", "application/pdf",
     "40000000-0000-0000-0000-000000000007", "14 days",
     make_pdf("Roofing Contractor Invoice", ["Claim: CLM-1007", "Policy: POL-HOME-1007", "Storm tile replacement and sealing", "Total: 2100.00 EUR"])),

    ("d0000000-0000-0000-0000-000000000010", "CLM-1008", "hotel-receipt-clm-1008.pdf", "application/pdf",
     "40000000-0000-0000-0000-000000000008", "12 days",
     make_pdf("Hotel Booking Cancellation Receipt", ["Claim: CLM-1008", "Policy: POL-TRAVEL-1008", "Non-refundable booking cancelled", "Total: 1800.00 EUR"])),

    ("d0000000-0000-0000-0000-000000000011", "CLM-1009", "physio-referral-clm-1009.pdf", "application/pdf",
     "40000000-0000-0000-0000-000000000009", "4 days",
     make_pdf("Orthopedic Referral & Physio Invoice", ["Claim: CLM-1009", "Policy: POL-HEALTH-1009", "10x knee rehabilitation sessions", "Total: 640.00 EUR"])),

    ("d0000000-0000-0000-0000-000000000012", "CLM-1010", "fender-damage-photo-clm-1010.png", "image/png",
     "40000000-0000-0000-0000-000000000010", "3 days",
     make_png(320, 200, (245, 238, 225), (210, 120, 30))),
]

print("-- Run against: documents_staging")
print("DO $$")
print("BEGIN")
print("    IF to_regclass('public.documents') IS NULL THEN")
print("        RAISE EXCEPTION 'Table \"documents\" does not exist yet in documents_staging. Start document-service once first.';")
print("    END IF;")
print("END $$;")
print()
print("INSERT INTO documents (id, claim_id, file_name, content_type, file_size, file_data, uploaded_by_id, uploaded_at)")
print("VALUES")

rows = []
for doc_id, claim_id, fname, ctype, uploader, age, raw_bytes in docs:
    b64 = base64.b64encode(raw_bytes).decode("ascii")
    rows.append(
        f"    ('{doc_id}'::uuid, '{claim_id}', '{fname}', '{ctype}', {len(raw_bytes)}, decode('{b64}', 'base64'), '{uploader}', NOW() - INTERVAL '{age}')"
    )

print(",\n".join(rows))
print("ON CONFLICT (id) DO NOTHING;")
print()
print("SELECT id, claim_id, file_name, content_type, file_size, octet_length(file_data) AS actual_bytes FROM documents ORDER BY claim_id, file_name;")