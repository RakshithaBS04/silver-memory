# FeeMaster 360 - School Fee Management System

A comprehensive school fee management system built with React.js frontend and .NET Core backend.

## Features

### 🎯 **Core Functionality**
- **Student Management**: Registration, approval, and profile management
- **Fee Management**: Tuition, Library, and Bus fee tracking
- **Payment Processing**: Online payments and manual payment recording
- **User Management**: Admin, Staff, and Parent role-based access
- **Dashboard Analytics**: Real-time statistics and insights

### 💳 **Payment System**
- **Online Payments**: Secure payment gateway integration
- **Manual Payments**: Cash and cheque payment recording
- **Receipt Generation**: Automated PDF receipt generation
- **Fine Calculation**: Automatic late fee calculation (₹50/day after 15th)
- **SMS & Email Notifications**: Payment confirmations with receipts

### 👥 **User Roles**
- **Admin**: Full system access and management
- **Staff**: Class-specific student and payment management
- **Parent**: View children's fees and make payments

### 📊 **Analytics & Reporting**
- Payment statistics and trends
- Student enrollment tracking
- Fee collection monitoring
- Overdue payment alerts

## Technology Stack

### Frontend
- **React.js** with TypeScript
- **Material-UI (MUI)** for components
- **React Router** for navigation
- **Axios** for API calls
- **React Toastify** for notifications

### Backend
- **.NET Core 8** Web API
- **Entity Framework Core** for database
- **SQL Server** database
- **AutoMapper** for object mapping
- **JWT Authentication** for security

## Project Structure

```
React-Project/
├── schoolfee-frontend/          # React frontend
│   ├── src/
│   │   ├── components/          # Reusable components
│   │   ├── pages/              # Page components
│   │   ├── services/           # API services
│   │   ├── context/            # React context
│   │   └── types/              # TypeScript types
│   └── package.json
├── SchoolFeeManagementAPI/      # .NET Core backend
│   ├── Controllers/            # API controllers
│   ├── Services/              # Business logic
│   ├── Models/                # Database models
│   ├── DTOs/                  # Data transfer objects
│   └── Repositories/          # Data access layer
└── README.md
```

## Getting Started

### Prerequisites
- Node.js (v16 or higher)
- .NET Core 8 SDK
- SQL Server

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/RakshithaBS04/react_project.git
   cd react_project
   ```

2. **Setup Backend**
   ```bash
   cd SchoolFeeManagementAPI/SchoolFeeManagementAPI
   dotnet restore
   dotnet ef database update
   dotnet run
   ```

3. **Setup Frontend**
   ```bash
   cd schoolfee-frontend
   npm install
   npm start
   ```

### Default Access
- **Admin**: admin@school.com / Admin@123
- **Frontend**: http://localhost:5173
- **Backend API**: http://localhost:5000

## Key Features Implemented

### 🔐 **Authentication & Authorization**
- JWT-based authentication
- Role-based access control
- User approval workflow

### 💰 **Payment Management**
- Multiple fee types (Tuition, Library, Bus)
- Monthly and yearly payment options
- Automatic fine calculation
- Receipt generation and email delivery

### 📱 **Notifications**
- SMS notifications for payments
- Email notifications with PDF receipts
- Real-time dashboard updates

### 🎨 **Modern UI/UX**
- Responsive design
- Material Design components
- Interactive dashboards
- Real-time data updates

## API Endpoints

### Authentication
- `POST /api/Auth/login` - User login
- `POST /api/Auth/register` - User registration

### Students
- `GET /api/Student` - Get all students
- `POST /api/Student/register` - Register new student

### Payments
- `GET /api/Payment` - Get all payments
- `POST /api/Payment/manual-payment` - Record manual payment
- `GET /api/Payment/receipt/{id}` - Download receipt

### Dashboard
- `GET /api/Dashboard/admin` - Admin dashboard data
- `GET /api/Dashboard/parent/{id}` - Parent dashboard data

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## License

This project is licensed under the MIT License.

## Contact

**Developer**: Rakshitha BS  
**Email**: rakshitha.bs04@gmail.com  
**GitHub**: https://github.com/RakshithaBS04

---

**FeeMaster 360** - Streamlining school fee management with modern technology! 🚀