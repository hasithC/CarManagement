import axios from 'axios';

// Use proxy in development, full URL in production
const API_BASE_URL = process.env.NODE_ENV === 'development' 
  ? 'http://localhost:5114/api' 
  : 'http://localhost:5114/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Cars API
export const carsApi = {
  // Get all cars
  getAllCars: () => api.get('/cars'),
  
  // Get car by ID
  getCar: (id) => api.get(`/cars/${id}`),
  
  // Update car kilometers
  updateKilometers: (id, kilometers) => 
    api.put(`/cars/${id}/kilometers`, { kilometers }),
  
  // Create new car
  createCar: (carData) => api.post('/cars', carData),
  
  // Delete car
  deleteCar: (id) => api.delete(`/cars/${id}`),
};

// Users API
export const usersApi = {
  // Get all users
  getAllUsers: () => api.get('/users'),
  
  // Get user by ID
  getUser: (id) => api.get(`/users/${id}`),
  
  // Create new user
  createUser: (userData) => api.post('/users', userData),
  
  // Update user
  updateUser: (id, userData) => api.put(`/users/${id}`, userData),
  
  // Delete user
  deleteUser: (id) => api.delete(`/users/${id}`),
};

// Alerts API
export const alertsApi = {
  // Get all alerts
  getAllAlerts: () => api.get('/alerts'),
  
  // Get pending alerts
  getPendingAlerts: () => api.get('/alerts/pending'),
  
  // Send email alert
  sendEmailAlert: (carId) => api.post(`/alerts/send-email/${carId}`),
  
  // Send SMS alert
  sendSmsAlert: (carId) => api.post(`/alerts/send-sms/${carId}`),
};

export default api;