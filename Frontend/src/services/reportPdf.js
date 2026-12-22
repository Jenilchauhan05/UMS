import { jsPDF } from 'jspdf';
import { autoTable } from 'jspdf-autotable';

// Read the same export that the user downloads, including quoted commas and line breaks.
export function csvRows(text) {
  const rows = [];
  let row = [], value = '', quoted = false;
  for (let i = 0; i < text.length; i++) {
    const c = text[i];
    if (c === '"') {
      if (quoted && text[i + 1] === '"') { value += '"'; i++; }
      else quoted = !quoted;
    } else if (!quoted && (c === ',' || c === '\n' || c === '\r')) {
      row.push(value);
      value = '';
      if (c !== ',') {
        rows.push(row);
        row = [];
        if (c === '\r' && text[i + 1] === '\n') i++;
      }
    } else value += c;
  }
  if (value || row.length) rows.push([...row, value]);
  return rows;
}

const layouts = {
  students: [['EnrollmentNumber', 'Enrollment no.'], ['StudentName', 'Student'], ['SemesterName', 'Semester'],
    ['Division', 'Division'], ['RollNo', 'Roll no.']],
  attendance: [['StudentName', 'Student'], ['SubjectName', 'Subject'], ['PresentLectures', 'Present'],
    ['TotalLectures', 'Lectures'], ['Percentage', 'Attendance']],
  results: [['StudentName', 'Student'], ['ExamName', 'Exam'], ['SubjectName', 'Subject'], ['InternalMarks', 'Internal'],
    ['ExternalMarks', 'External'], ['TotalMarks', 'Total'], ['Percentage', 'Subject %'], ['ExamPercentage', 'Exam %']]
};

export function createPdf(type, text, filters = []) {
  const [head, ...rows] = csvRows(text.replace(/^\uFEFF/, ''));
  const fields = layouts[type];
  const indices = fields.map(([key]) => head.indexOf(key));
  if (indices.some(i => i < 0)) throw new Error('Report columns are missing. Restart the updated API and try again.');
  const data = rows.map(row => indices.map((index, j) => {
    const value = row[index] ?? '';
    return fields[j][0].endsWith('Percentage') && value !== '' ? Number(value).toFixed(2) + '%' : value;
  }));
  const doc = new jsPDF({ orientation: 'landscape', unit: 'pt', format: 'a4', compress: true });
  const title = { students: 'Student report', attendance: 'Attendance report', results: 'Result report' }[type];
  const width = doc.internal.pageSize.getWidth();
  const height = doc.internal.pageSize.getHeight();
  const date = new Date().toLocaleDateString('en-GB');
  doc.setProperties({ title, author: 'University Management System' });
  doc.setFont('helvetica', 'normal').setFontSize(9);
  const notes = doc.splitTextToSize(filters.join('   /   ') || 'All records', width - 72).slice(0, 4);
  const top = 100 + notes.length * 11;
  autoTable(doc, {
    head: [fields.map(([, label]) => label)], body: data,
    startY: top, margin: { left: 36, right: 36, top, bottom: 48 },
    styles: { fontSize: 9, cellPadding: 7, textColor: [31, 45, 67], overflow: 'linebreak' },
    headStyles: { fillColor: [26, 67, 106], textColor: 255 },
    alternateRowStyles: { fillColor: [240, 246, 250] },
    rowPageBreak: 'avoid',
    didParseCell({ section, column, cell }) {
      if (section === 'body' && type === 'attendance' && column.index === 4 && parseFloat(cell.raw) < 75)
        cell.styles.textColor = [183, 40, 49];
    },
    willDrawPage() {
      doc.setFillColor(18, 125, 126).rect(36, 26, 4, 42, 'F');
      doc.setTextColor(18, 125, 126).setFont('helvetica', 'bold').setFontSize(9);
      doc.text('UNIVERSITY MANAGEMENT SYSTEM', 50, 36);
      doc.setTextColor(23, 50, 78).setFontSize(22).text(title, 50, 62);
      doc.setFontSize(10).text(rows.length + (rows.length === 1 ? ' record' : ' records'), width - 36, 40, { align: 'right' });
      doc.setFont('helvetica', 'normal').setTextColor(72, 91, 112).text(date, width - 36, 60, { align: 'right' });
      doc.setFontSize(9).text(notes, 36, 85);
    }
  });
  if (!rows.length) doc.text('No matching records.', 44, top + 45);
  const pages = doc.getNumberOfPages();
  for (let page = 1; page <= pages; page++) {
    doc.setPage(page);
    doc.setDrawColor(210, 220, 229).line(36, height - 37, width - 36, height - 37);
    doc.setTextColor(72, 91, 112).setFontSize(9).setFont('helvetica', 'normal');
    doc.text(type === 'results' ? 'Exam % averages all recorded subjects for this enrollment and exam. Each subject is out of 100.' : title, 36, height - 21);
    doc.text('Page ' + page + ' of ' + pages, width - 36, height - 21, { align: 'right' });
  }
  return doc.output('blob');
}
