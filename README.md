# 🚗 Car Service Management System

<div align="center">

![Car Service](https://img.shields.io/badge/Car%20Service-Management-blue)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![React](https://img.shields.io/badge/React-18-blue)
![SQLite](https://img.shields.io/badge/SQLite-Database-green)
![Status](https://img.shields.io/badge/Status-Complete-brightgreen)

**A comprehensive full-stack web application for managing car services with automated alert system**

[Demo](#demo) • [Features](#features) • [Installation](#installation) • [API Documentation](#api-documentation) • [Screenshots](#screenshots)

</div>

---

## 🎯 Project Overview

This system manages **600+ cars for fleet owners**, where each car is assigned to a different user. The system tracks car details and automatically sends service alerts when cars reach specific mileage thresholds.

### 🎨 Key Features

- ✅ **Car Management**: Track car number plates, current kilometers, and user assignments
- ✅ **User Management**: Manage car users with contact information  
- ✅ **Service Alerts**: Automatic email/SMS alerts at 900km for 1000km service scheduling
- ✅ **Unique Constraints**: No duplicate car number plates allowed
- ✅ **Real-time Updates**: Update car kilometers and trigger alerts automatically
- ✅ **Professional UI**: Material-UI components with responsive design
- ✅ **RESTful APIs**: Clean, well-documented API endpoints

## 🏗️ Architecture & Technology Stack

**Backend:**
- .NET 8 C# Web API
- Entity Framework Core (Model-First)
- SQLite Database
- RESTful API Design

**Frontend:**
- React.js 18
- Material-UI (MUI)
- Axios for API calls
- Modern React Hooks

**Development:**
- Visual Studio Code
- Git Version Control
- Cross-platform compatibility

## 📁 Project Structure

```
/
├── CarServiceAPI/                 # .NET Web API Backend
│   ├── Controllers/              # API Controllers
│   │   ├── CarsController.cs
│   │   ├── UsersController.cs
│   │   └── AlertsController.cs
│   ├── Models/                   # Entity Models
│   │   ├── Car.cs
│   │   ├── User.cs
│   │   ├── Owner.cs
│   │   └── ServiceAlert.cs
│   ├── Data/                     # Database Context
│   │   └── CarServiceDbContext.cs
│   ├── Program.cs                # Application entry point
│   └── appsettings.json          # Configuration
│
└── car-service-frontend/         # React Frontend
    ├── src/
    │   ├── components/           # React Components
    │   │   ├── CarsList.js
    │   │   ├── UsersList.js
    │   │   └── AlertsHistory.js
    │   ├── services/             # API Services
    │   │   └── api.js
    │   └── App.js                # Main App Component
    └── package.json
```

## 🚀 Getting Started

### Prerequisites

- .NET 8 SDK
- Node.js (16+ recommended)
- npm or yarn

### Backend Setup (.NET API)

1. **Navigate to the API directory:**
   ```bash
   cd CarServiceAPI
   ```

2. **Install dependencies:**
   ```bash
   dotnet restore
   ```

3. **Update database connection (optional):**
   - Edit `appsettings.json` to customize SQLite database path
   - Configure email/SMS settings for real alerts

4. **Run the API:**
   ```bash
   dotnet run
   ```
   - API will be available at: `https://localhost:7141`
   - Swagger documentation: `https://localhost:7141/swagger`

### Frontend Setup (React)

1. **Navigate to the frontend directory:**
   ```bash
   cd car-service-frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Start the development server:**
   ```bash
   npm start
   ```
   - Frontend will be available at: `http://localhost:3000`

## 📊 Database Schema

### Car Table
- `CarId` (PK)
- `NumberPlate` (Unique)
- `CurrentKilometers`
- `NextServiceKm`
- `LastServiceDate`
- `IsAlertSent`
- `UserId` (FK)
- `OwnerId` (FK)

### User Table
- `UserId` (PK)
- `Name`
- `Email` (Unique)
- `PhoneNumber`
- `Address`

### Owner Table
- `OwnerId` (PK)
- `Name`
- `Email`
- `CompanyName`

### ServiceAlert Table
- `AlertId` (PK)
- `CarId` (FK)
- `CurrentKm`
- `AlertKm` (900)
- `ServiceDueKm` (1000)
- `EmailSent`
- `SmsSent`
- `AlertSentDate`

## 🔔 Alert System

### Service Alert Logic
1. **Alert Trigger**: When a car reaches **900 kilometers**
2. **Service Due**: At **1000 kilometers**
3. **Alert Channels**: Email and SMS to car user
4. **Alert Source**: Sent from owner's contact information

### Alert Process
1. Update car kilometers in the system
2. System automatically checks if car ≥ 900km
3. If threshold reached, creates service alert record
4. Owner can send email/SMS alerts to users
5. System tracks alert delivery status

## 🛠️ API Endpoints

### Cars Controller
- `GET /api/cars` - Get all cars with user details
- `GET /api/cars/{id}` - Get specific car
- `PUT /api/cars/{id}/kilometers` - Update car kilometers
- `POST /api/cars` - Create new car
- `DELETE /api/cars/{id}` - Delete car

### Users Controller
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get specific user
- `POST /api/users` - Create new user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

### Alerts Controller
- `GET /api/alerts` - Get all service alerts
- `GET /api/alerts/pending` - Get pending alerts
- `POST /api/alerts/send-email/{carId}` - Send email alert
- `POST /api/alerts/send-sms/{carId}` - Send SMS alert

## 💡 Usage Instructions

### 1. Managing Cars
- View all cars with current status
- Update car kilometers to trigger service alerts
- Each car must have a unique number plate
- Cars are automatically assigned to different users

### 2. Service Alerts
- System automatically detects when cars reach 900km
- Owner can send email/SMS alerts to users
- Alerts remind users to service at 1000km
- Track alert history and delivery status

### 3. User Management
- Add new car users
- Update user contact information
- View cars assigned to each user

## 🔧 Configuration

### Email Settings (appsettings.json)
```json
{
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUser": "your-email@gmail.com",
    "SmtpPassword": "your-app-password",
    "FromEmail": "owner@carservice.com",
    "FromName": "Car Service Owner"
  }
}
```

### SMS Settings (appsettings.json)
```json
{
  "SmsSettings": {
    "AccountSid": "your-twilio-account-sid",
    "AuthToken": "your-twilio-auth-token",
    "FromNumber": "+1234567890"
  }
}
```

## 🎯 Key Benefits

- **No Hard Coding**: All configurations are externalized
- **Beginner Friendly**: Clear separation of concerns
- **Model-First Approach**: Database generated from C# models
- **Responsive UI**: Material-UI components for modern UX
- **Real-time Updates**: Automatic status updates and alerts
- **Scalable Architecture**: RESTful APIs for easy integration

## 🚨 Important Notes

1. **Database Creation**: SQLite database is created automatically on first run
2. **Sample Data**: System includes 10 sample cars and users for testing
3. **Alert Simulation**: Email/SMS sending is simulated in development
4. **CORS Configuration**: Backend configured to accept React frontend requests
5. **Unique Constraints**: Number plates and user emails must be unique

## � Screenshots

### Cars Management Dashboard
![Cars Dashboard](https://via.placeholder.com/800x400/1976d2/ffffff?text=Cars+Management+Dashboard)

### Service Alerts System  
![Service Alerts](https://via.placeholder.com/800x400/dc004e/ffffff?text=Service+Alerts+System)

### Users Management
![Users Management](https://via.placeholder.com/800x400/4caf50/ffffff?text=Users+Management)

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👨‍💻 Author

**Your Name**
- GitHub: [@yourusername](https://github.com/yourusername)
- LinkedIn: [Your LinkedIn](https://linkedin.com/in/yourprofile)
- Email: your.email@example.com

## 🙏 Acknowledgments

- [Material-UI](https://mui.com/) for the beautiful React components
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/) for database management
- [React.js](https://reactjs.org/) for the frontend framework
- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/) for the backend API

---

<div align="center">

**⭐ Star this repo if you found it helpful! ⭐**

Made with ❤️ and ☕

</div>