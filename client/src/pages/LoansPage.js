import React, { useEffect, useState } from 'react';
import { getLoans, addLoan } from '../utils/api';

function LoansPage({ token }) {
  const [loans, setLoans] = useState([]);
  const [lender, setLender] = useState('');
  const [principal, setPrincipal] = useState('');
  const [outstanding, setOutstanding] = useState('');
  const [error, setError] = useState(null);

  useEffect(() => {
    async function fetchLoans() {
      try {
        const response = await getLoans(token);
        setLoans(response.data);
      } catch (err) {
        setError('Failed to load loans');
      }
    }
    fetchLoans();
  }, [token]);

  const handleAdd = async (e) => {
    e.preventDefault();
    try {
      const newLoan = { lender, principal: parseFloat(principal), outstanding: parseFloat(outstanding) };
      const response = await addLoan(token, newLoan);
      setLoans([...loans, response.data]);
      setLender('');
      setPrincipal('');
      setOutstanding('');
    } catch (err) {
      setError('Failed to add loan');
    }
  };

  return (
    <div style={{ padding: '2rem' }}>
      <h2>Loans</h2>
      {error && <div style={{ color: 'red' }}>{error}</div>}
      <ul>
        {loans.map(loan => (
          <li key={loan.id}>{loan.lender}: Principal {loan.principal}, Outstanding {loan.outstanding}</li>
        ))}
      </ul>
      <form onSubmit={handleAdd} style={{ marginTop: '2rem' }}>
        <div>
          <label>Lender</label>
          <input value={lender} onChange={(e) => setLender(e.target.value)} required />
        </div>
        <div>
          <label>Principal</label>
          <input type="number" value={principal} onChange={(e) => setPrincipal(e.target.value)} required />
        </div>
        <div>
          <label>Outstanding</label>
          <input type="number" value={outstanding} onChange={(e) => setOutstanding(e.target.value)} required />
        </div>
        <button type="submit">Add Loan</button>
      </form>
    </div>
  );
}

export default LoansPage;