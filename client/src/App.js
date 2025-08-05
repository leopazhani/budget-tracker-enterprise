import React, { useState } from 'react';
import { Switch, Route, Redirect, Link, useHistory } from 'react-router-dom';
import LoginPage from './pages/LoginPage';
import DashboardPage from './pages/DashboardPage';
import FundsPage from './pages/FundsPage';
import LoansPage from './pages/LoansPage';

function App() {
  const [token, setToken] = useState(localStorage.getItem('jwt') || null);
  const history = useHistory();

  const handleLogout = () => {
    setToken(null);
    localStorage.removeItem('jwt');
    history.push('/login');
  };

  return (
    <div>
      {token && (
        <nav style={{ display: 'flex', gap: '1rem', padding: '1rem', background: '#f0f0f0' }}>
          <Link to="/dashboard">Dashboard</Link>
          <Link to="/funds">Funds</Link>
          <Link to="/loans">Loans</Link>
          <button onClick={handleLogout}>Logout</button>
        </nav>
      )}
      <Switch>
        <Route path="/login">
          {token ? <Redirect to="/dashboard" /> : <LoginPage setToken={setToken} />}
        </Route>
        <Route path="/dashboard">
          {token ? <DashboardPage token={token} /> : <Redirect to="/login" />}
        </Route>
        <Route path="/funds">
          {token ? <FundsPage token={token} /> : <Redirect to="/login" />}
        </Route>
        <Route path="/loans">
          {token ? <LoansPage token={token} /> : <Redirect to="/login" />}
        </Route>
        <Redirect from="/" to="/dashboard" />
      </Switch>
    </div>
  );
}

export default App;