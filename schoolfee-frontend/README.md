# SchoolFee Pro - Frontend

A modern, responsive React application for school fee management built with Material-UI.

## Features

- **Authentication System**: Login/Register with role-based access control
- **Admin Dashboard**: Comprehensive overview with statistics and charts
- **Student Management**: View, approve, and manage student registrations
- **Payment Management**: Track payments, generate receipts, and manage overdue fees
- **Responsive Design**: Works seamlessly on desktop, tablet, and mobile devices
- **Modern UI**: Built with Material-UI for a professional look and feel

## Tech Stack

- **React 19** with TypeScript
- **Material-UI (MUI)** for UI components
- **React Router** for navigation
- **Axios** for API communication
- **Vite** for fast development and building

## Getting Started

### Prerequisites

- Node.js (v16 or higher)
- npm or yarn

### Installation

1. Install dependencies:
```bash
npm install --legacy-peer-deps
```

2. Start the development server:
```bash
npm run dev
```

3. Open your browser and navigate to `http://localhost:5173`

### Backend Integration

Make sure your backend API is running on `https://localhost:7001` before using the application.

## User Roles

- **Admin**: Full access to all features including user management and approvals
- **Staff**: Access to student and payment management
- **Parent**: View their children's information and make payments

## Demo Credentials

For testing purposes, you can use these demo accounts:

- **Admin**: admin@school.com / password123
- **Staff**: staff@school.com / password123
- **Parent**: parent@school.com / password123

## Available Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm run preview` - Preview production build
- `npm run lint` - Run ESLint

## Project Structure

```
src/
├── components/          # Reusable UI components
│   ├── auth/           # Authentication components
│   ├── dashboard/      # Dashboard components
│   ├── layout/         # Layout components
│   └── common/         # Common/shared components
├── pages/              # Page components
├── services/           # API services
├── context/            # React context providers
├── types/              # TypeScript type definitions
└── App.tsx             # Main application component
```

## Features Overview

### Dashboard
- Role-specific dashboards with relevant statistics
- Quick action buttons for common tasks
- Recent activity feed
- System status indicators

### Student Management
- View all students with filtering and search
- Approve pending student registrations
- Detailed student information modal
- Export student data

### Payment Management
- Track all payments with status indicators
- Filter by payment status (Paid, Pending, Overdue)
- Generate and download receipts
- Payment reminders and notifications

### Authentication
- Secure login/register system
- Role-based access control
- Protected routes
- Session management

## Customization

The application uses Material-UI's theming system. You can customize colors, typography, and component styles by modifying the theme in `App.tsx`.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## License

This project is licensed under the MIT License.