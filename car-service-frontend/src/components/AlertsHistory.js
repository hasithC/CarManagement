import React, { useState, useEffect } from 'react';
import {
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  Typography,
  Box,
  Alert,
  CircularProgress,
  Chip
} from '@mui/material';
import { alertsApi } from '../services/api';

const AlertsHistory = () => {
  const [alerts, setAlerts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    fetchAlerts();
  }, []);

  const fetchAlerts = async () => {
    try {
      setLoading(true);
      const response = await alertsApi.getAllAlerts();
      setAlerts(response.data);
    } catch (err) {
      setError('Failed to fetch alerts history. Make sure the API server is running.');
      console.error('Error fetching alerts:', err);
    } finally {
      setLoading(false);
    }
  };

  if (loading) {
    return (
      <Box display="flex" justifyContent="center" alignItems="center" minHeight="200px">
        <CircularProgress />
      </Box>
    );
  }

  return (
    <Box>
      <Typography variant="h4" gutterBottom>
        Service Alerts History
      </Typography>
      
      {error && (
        <Alert severity="error" sx={{ mb: 2 }} onClose={() => setError('')}>
          {error}
        </Alert>
      )}

      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>Car Number Plate</TableCell>
              <TableCell>User Name</TableCell>
              <TableCell>Contact</TableCell>
              <TableCell>Current KM</TableCell>
              <TableCell>Service Due KM</TableCell>
              <TableCell>Email Status</TableCell>
              <TableCell>SMS Status</TableCell>
              <TableCell>Alert Sent Date</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {alerts.length === 0 ? (
              <TableRow>
                <TableCell colSpan={8} align="center">
                  <Typography variant="body2" color="text.secondary">
                    No service alerts found
                  </Typography>
                </TableCell>
              </TableRow>
            ) : (
              alerts.map((alert) => (
                <TableRow key={alert.alertId}>
                  <TableCell>
                    <Typography variant="h6">{alert.carNumberPlate}</Typography>
                  </TableCell>
                  <TableCell>{alert.userName}</TableCell>
                  <TableCell>
                    <Typography variant="caption" display="block">
                      {alert.userEmail}
                    </Typography>
                    <Typography variant="caption" display="block">
                      {alert.userPhone}
                    </Typography>
                  </TableCell>
                  <TableCell>
                    <Typography variant="h6" color="error">
                      {alert.currentKm} km
                    </Typography>
                  </TableCell>
                  <TableCell>{alert.serviceDueKm} km</TableCell>
                  <TableCell>
                    <Chip
                      label={alert.emailSent ? 'Sent' : 'Pending'}
                      color={alert.emailSent ? 'success' : 'default'}
                      size="small"
                    />
                  </TableCell>
                  <TableCell>
                    <Chip
                      label={alert.smsSent ? 'Sent' : 'Pending'}
                      color={alert.smsSent ? 'success' : 'default'}
                      size="small"
                    />
                  </TableCell>
                  <TableCell>
                    {alert.alertSentDate 
                      ? new Date(alert.alertSentDate).toLocaleString()
                      : 'Not sent'
                    }
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
};

export default AlertsHistory;