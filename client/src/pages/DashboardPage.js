import React, { useEffect, useState } from 'react';
import { getBudgets } from '../utils/api';
import { Line } from 'react-chartjs-2';
import Chart from 'chart.js/auto';

function DashboardPage({ token }) {
  const [data, setData] = useState([]);
  const [error, setError] = useState(null);

  useEffect(() => {
    async function fetchBudgets() {
      try {
        const response = await getBudgets(token);
        setData(response.data);
      } catch (err) {
        setError('Failed to load budgets');
      }
    }
    fetchBudgets();
  }, [token]);

  // group budgets by month string
  const grouped = {};
  data.forEach(item => {
    const month = new Date(item.month).toLocaleDateString('en-US', { month: 'short', year: 'numeric' });
    if (!grouped[month]) {
      grouped[month] = { planned: 0, actual: 0 };
    }
    grouped[month].planned += item.plannedAmount;
    grouped[month].actual += item.actualAmount;
  });

  const labels = Object.keys(grouped);
  const plannedData = labels.map(l => grouped[l].planned);
  const actualData = labels.map(l => grouped[l].actual);

  const chartData = {
    labels,
    datasets: [
      {
        label: 'Planned',
        data: plannedData,
        fill: false,
        borderColor: 'rgba(75,192,192,1)',
        tension: 0.1
      },
      {
        label: 'Actual',
        data: actualData,
        fill: false,
        borderColor: 'rgba(255,99,132,1)',
        tension: 0.1
      }
    ]
  };

  return (
    <div style={{ padding: '2rem' }}>
      <h2>Dashboard</h2>
      {error && <div style={{ color: 'red' }}>{error}</div>}
      <div style={{ maxWidth: '800px', margin: '0 auto' }}>
        <Line data={chartData} />
      </div>
    </div>
  );
}

export default DashboardPage;