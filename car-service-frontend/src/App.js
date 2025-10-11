import React, { useState } from 'react';
import {
  AppBar,
  Toolbar,
  Typography,
  Container,
  Tabs,
  Tab,
  Box,
  ThemeProvider,
  createTheme,
  CssBaseline
} from '@mui/material';
import { DirectionsCar, People, Notifications } from '@mui/icons-material';
import CarsList from './components/CarsList';
import UsersList from './components/UsersList';
import AlertsHistory from './components/AlertsHistory';
import './App.css';

const theme = createTheme({
  palette: {
    primary: {
      main: '#1976d2',
    },
    secondary: {
      main: '#dc004e',
    },
  },
});

function TabPanel({ children, value, index, ...other }) {
  return (
    <div
      role="tabpanel"
      hidden={value !== index}
      id={`tabpanel-${index}`}
      aria-labelledby={`tab-${index}`}
      {...other}
    >
      {value === index && (
        <Box sx={{ p: 3 }}>
          {children}
        </Box>
      )}
    </div>
  );
}

function App() {
  const [tabValue, setTabValue] = useState(0);

  const handleTabChange = (event, newValue) => {
    setTabValue(newValue);
  };

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <div className="App">
        <AppBar position="static">
          <Toolbar>
            <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
              Car Service Management System
            </Typography>
          </Toolbar>
        </AppBar>
        
        <Container maxWidth="xl">
          <Box sx={{ borderBottom: 1, borderColor: 'divider', mt: 2 }}>
            <Tabs value={tabValue} onChange={handleTabChange} aria-label="nav tabs">
              <Tab
                icon={<DirectionsCar />}
                iconPosition="start"
                label="Cars"
                id="tab-0"
                aria-controls="tabpanel-0"
              />
              <Tab
                icon={<People />}
                iconPosition="start"
                label="Users"
                id="tab-1"
                aria-controls="tabpanel-1"
              />
              <Tab
                icon={<Notifications />}
                iconPosition="start"
                label="Alerts History"
                id="tab-2"
                aria-controls="tabpanel-2"
              />
            </Tabs>
          </Box>

          <TabPanel value={tabValue} index={0}>
            <CarsList />
          </TabPanel>
          
          <TabPanel value={tabValue} index={1}>
            <UsersList />
          </TabPanel>
          
          <TabPanel value={tabValue} index={2}>
            <AlertsHistory />
          </TabPanel>
        </Container>
      </div>
    </ThemeProvider>
  );
}

export default App;
