from pathlib import Path
from docx import Document


ROOT = Path(r"E:\Study\HufShop")
DOCS = ROOT / "docs"


FILES = [
    ("Technical_Design.md", "Technical_Design.docx"),
    ("Application_Code.md", "Application_Code.docx"),
    ("API_Specification.md", "API_Specification.docx"),
    ("Test_Scenarios.md", "Test_Scenarios.docx"),
    ("UAT_Checklist.md", "UAT_Checklist.docx"),
    ("Handover_Document.md", "Handover_Document.docx"),
    ("User_Manual.md", "User_Manual.docx"),
]


def add_markdown_to_doc(doc: Document, text: str) -> None:
    for raw_line in text.splitlines():
        line = raw_line.rstrip()
        if not line.strip():
            doc.add_paragraph("")
            continue

        if line.startswith("# "):
            doc.add_heading(line[2:].strip(), level=1)
            continue
        if line.startswith("## "):
            doc.add_heading(line[3:].strip(), level=2)
            continue
        if line.startswith("### "):
            doc.add_heading(line[4:].strip(), level=3)
            continue
        if line.startswith("- [ ] "):
            doc.add_paragraph(line[6:].strip(), style="List Bullet")
            continue
        if line.startswith("- "):
            doc.add_paragraph(line[2:].strip(), style="List Bullet")
            continue
        if line[:2].isdigit() and line[1:3] == ". ":
            doc.add_paragraph(line[3:].strip(), style="List Number")
            continue
        if line.startswith("```"):
            continue

        doc.add_paragraph(line)


def build_single_doc(md_name: str, docx_name: str) -> None:
    md_path = DOCS / md_name
    docx_path = DOCS / docx_name
    text = md_path.read_text(encoding="utf-8")
    doc = Document()
    add_markdown_to_doc(doc, text)
    doc.save(docx_path)


def build_consolidated() -> None:
    consolidated = Document()
    consolidated.add_heading("HufShop - Consolidated Documentation", level=1)
    consolidated.add_paragraph("Generated from project markdown documentation files.")
    consolidated.add_paragraph("")

    for md_name, _ in FILES:
        md_path = DOCS / md_name
        title = md_name.replace(".md", "").replace("_", " ")
        consolidated.add_page_break()
        consolidated.add_heading(title, level=1)
        text = md_path.read_text(encoding="utf-8")
        add_markdown_to_doc(consolidated, text)

    consolidated.save(DOCS / "HufShop_Consolidated_Documentation.docx")


def main() -> None:
    DOCS.mkdir(parents=True, exist_ok=True)
    for md_name, docx_name in FILES:
        build_single_doc(md_name, docx_name)
    build_consolidated()
    print("DOCX generation completed.")


if __name__ == "__main__":
    main()
