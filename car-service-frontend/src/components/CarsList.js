import React, { useState, useEffect } from 'react';
import {
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Paper,
  Button,
  Typography,
  Box,
  Chip,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Alert,
  CircularProgress
} from '@mui/material';
import { Edit, Warning, CheckCircle, Email, Sms } from '@mui/icons-material';
import { carsApi, alertsApi } from '../services/api';

const CarsList = () => {
  const [cars, setCars] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [editDialog, setEditDialog] = useState(false);
  const [selectedCar, setSelectedCar] = useState(null);
  const [newKilometers, setNewKilometers] = useState('');
  const [alertMessage, setAlertMessage] = useState('');

  useEffect(() => {
    fetchCars();
  }, []);

  const fetchCars = async () => {
    try {
      setLoading(true);
      const response = await carsApi.getAllCars();
      setCars(response.data);
    } catch (err) {
      setError('Failed to fetch cars. Make sure the API server is running.');
      console.error('Error fetching cars:', err);
    } finally {
      setLoading(false);
    }
  };

  const handleEditKilometers = (car) => {
    setSelectedCar(car);
    setNewKilometers(car.currentKilometers.toString());
    setEditDialog(true);
  };

  const handleUpdateKilometers = async () => {
    try {
      await carsApi.updateKilometers(selectedCar.carId, parseInt(newKilometers));
      setAlertMessage(`Successfully updated kilometers for ${selectedCar.numberPlate}`);
      setEditDialog(false);
      fetchCars(); // Refresh the list
    } catch (err) {
      setError('Failed to update kilometers');
      console.error('Error updating kilometers:', err);
    }
  };

  const handleSendEmailAlert = async (carId) => {
    try {
      const response = await alertsApi.sendEmailAlert(carId);
      setAlertMessage(`Email alert sent successfully: ${response.data.message}`);
      fetchCars(); // Refresh the list
    } catch (err) {
      setError('Failed to send email alert');
      console.error('Error sending email:', err);
    }
  };

  const handleSendSmsAlert = async (carId) => {
    try {
      const response = await alertsApi.sendSmsAlert(carId);
      setAlertMessage(`SMS alert sent successfully: ${response.data.message}`);
      fetchCars(); // Refresh the list
    } catch (err) {
      setError('Failed to send SMS alert');
      console.error('Error sending SMS:', err);
    }
  };

  const getStatusChip = (car) => {
    if (car.alertDue) {
      return <Chip icon={<Warning />} label="Alert Due" color="warning" />;
    }
    if (car.serviceDue) {
      return <Chip icon={<Warning />} label="Service Due" color="error" />;
    }
    if (car.isAlertSent) {
      return <Chip icon={<CheckCircle />} label="Alert Sent" color="success" />;
    }
    return <Chip label="OK" color="default" />;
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
        Car Service Management
      </Typography>
      
      {error && (
        <Alert severity="error" sx={{ mb: 2 }} onClose={() => setError('')}>
          {error}
        </Alert>
      )}
      
      {alertMessage && (
        <Alert severity="success" sx={{ mb: 2 }} onClose={() => setAlertMessage('')}>
          {alertMessage}
        </Alert>
      )}

      <TableContainer component={Paper}>
        <Table>
          <TableHead>
            <TableRow>
              <TableCell>Number Plate</TableCell>
              <TableCell>User Name</TableCell>
              <TableCell>Current KM</TableCell>
              <TableCell>Next Service KM</TableCell>
              <TableCell>Status</TableCell>
              <TableCell>Last Service</TableCell>
              <TableCell>Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {cars.map((car) => (
              <TableRow key={car.carId}>
                <TableCell>
                  <Typography variant="h6">{car.numberPlate}</Typography>
                </TableCell>
                <TableCell>
                  <Typography>{car.userName}</Typography>
                  <Typography variant="caption" color="text.secondary">
                    {car.userEmail}
                  </Typography>
                  <br />
                  <Typography variant="caption" color="text.secondary">
                    {car.userPhone}
                  </Typography>
                </TableCell>
                <TableCell>
                  <Typography variant="h6" color={car.currentKilometers >= 900 ? 'error' : 'text.primary'}>
                    {car.currentKilometers} km
                  </Typography>
                </TableCell>
                <TableCell>{car.nextServiceKm} km</TableCell>
                <TableCell>{getStatusChip(car)}</TableCell>
                <TableCell>
                  {new Date(car.lastServiceDate).toLocaleDateString()}
                </TableCell>
                <TableCell>
                  <Box display="flex" gap={1} flexDirection="column">
                    <Button
                      size="small"
                      variant="outlined"
                      startIcon={<Edit />}
                      onClick={() => handleEditKilometers(car)}
                    >
                      Update KM
                    </Button>
                    {car.alertDue && (
                      <>
                        <Button
                          size="small"
                          variant="contained"
                          color="warning"
                          startIcon={<Email />}
                          onClick={() => handleSendEmailAlert(car.carId)}
                        >
                          Send Email
                        </Button>
                        <Button
                          size="small"
                          variant="contained"
                          color="info"
                          startIcon={<Sms />}
                          onClick={() => handleSendSmsAlert(car.carId)}
                        >
                          Send SMS
                        </Button>
                      </>
                    )}
                  </Box>
                </TableCell>
              </TableRow>
            ))}
          </TableBody>
        </Table>
      </TableContainer>

      {/* Edit Kilometers Dialog */}
      <Dialog open={editDialog} onClose={() => setEditDialog(false)}>
        <DialogTitle>Update Kilometers</DialogTitle>
        <DialogContent>
          <Typography variant="body2" gutterBottom>
            Car: {selectedCar?.numberPlate} - {selectedCar?.userName}
          </Typography>
          <TextField
            autoFocus
            margin="dense"
            label="Current Kilometers"
            type="number"
            fullWidth
            variant="outlined"
            value={newKilometers}
            onChange={(e) => setNewKilometers(e.target.value)}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setEditDialog(false)}>Cancel</Button>
          <Button onClick={handleUpdateKilometers} variant="contained">
            Update
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
};

export default CarsList;