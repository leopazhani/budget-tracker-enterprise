import axios from 'axios';

const API_BASE = process.env.REACT_APP_API_BASE || 'http://localhost:5000/api';

export function login(username, password) {
  return axios.post(`${API_BASE}/auth/login`, { username, password });
}

export function getBudgets(token) {
  return axios.get(`${API_BASE}/budget`, { headers: { Authorization: `Bearer ${token}` } });
}

export function addBudget(token, entry) {
  return axios.post(`${API_BASE}/budget`, entry, { headers: { Authorization: `Bearer ${token}` } });
}

export function getFunds(token) {
  return axios.get(`${API_BASE}/funds`, { headers: { Authorization: `Bearer ${token}` } });
}

export function addFund(token, fund) {
  return axios.post(`${API_BASE}/funds`, fund, { headers: { Authorization: `Bearer ${token}` } });
}

export function getLoans(token) {
  return axios.get(`${API_BASE}/loans`, { headers: { Authorization: `Bearer ${token}` } });
}

export function addLoan(token, loan) {
  return axios.post(`${API_BASE}/loans`, loan, { headers: { Authorization: `Bearer ${token}` } });
}