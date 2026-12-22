import { createPortal } from 'react-dom';
import { useEffect, useRef } from 'react';
import './Fees.css';

export default function FeeReceipt({ row, close }) {
  const dialog = useRef(null);
  useEffect(() => {
    const node = dialog.current;
    node.showModal();
    return () => node.close();
  }, []);
  return createPortal(<dialog ref={dialog} onCancel={close} aria-label="Fee receipt" className="fee-slip border-0 rounded shadow">
    <div className="text-secondary small">UNIVERSITY MANAGEMENT SYSTEM</div>
    <h3 className="mt-2">Fee receipt</h3>
    <p>{row.receiptNumber} · {row.paymentDate}</p><hr />
    <dl>
      <dt>Student</dt><dd>{row.studentName}</dd>
      <dt>Enrollment</dt><dd>{row.enrollmentNo}</dd>
      <dt>Semester</dt><dd>{row.semesterId}</dd>
      <dt>Fee</dt><dd>{row.title}</dd>
      <dt>Payment mode</dt><dd>{row.paymentMode}</dd>
      <dt>Reference</dt><dd>{row.referenceNo || '—'}</dd>
      <dt>Remarks</dt><dd>{row.remarks || '—'}</dd>
    </dl>
    <hr /><h4>Amount paid · ₹{row.amountPaid.toFixed(2)}</h4>
    <button className="btn btn-primary me-2 mt-3" onClick={() => window.print()}>Print</button>
    <button className="btn btn-outline-secondary mt-3" onClick={close}>Close</button>
  </dialog>, document.body);
}
