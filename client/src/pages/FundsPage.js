import React, { useEffect, useState } from 'react';
import { getFunds, addFund } from '../utils/api';

function FundsPage({ token }) {
  const [funds, setFunds] = useState([]);
  const [name, setName] = useState('');
  const [balance, setBalance] = useState('');
  const [error, setError] = useState(null);

  useEffect(() => {
    async function fetchFunds() {
      try {
        const response = await getFunds(token);
        setFunds(response.data);
      } catch (err) {
        setError('Failed to load funds');
      }
    }
    fetchFunds();
  }, [token]);

  const handleAdd = async (e) => {
    e.preventDefault();
    try {
      const newFund = { name, balance: parseFloat(balance) };
      const response = await addFund(token, newFund);
      setFunds([...funds, response.data]);
      setName('');
      setBalance('');
    } catch (err) {
      setError('Failed to add fund');
    }
  };

  return (
    <div style={{ padding: '2rem' }}>
      <h2>Funds</h2>
      {error && <div style={{ color: 'red' }}>{error}</div>}
      <ul>
        {funds.map(fund => (
          <li key={fund.id}>{fund.name}: {fund.balance}</li>
        ))}
      </ul>
      <form onSubmit={handleAdd} style={{ marginTop: '2rem' }}>
        <div>
          <label>Name</label>
          <input value={name} onChange={(e) => setName(e.target.value)} required />
        </div>
        <div>
          <label>Balance</label>
          <input type="number" value={balance} onChange={(e) => setBalance(e.target.value)} required />
        </div>
        <button type="submit">Add Fund</button>
      </form>
    </div>
  );
}

export default FundsPage;