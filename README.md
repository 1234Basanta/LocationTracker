A cross-platform mobile application built using .NET MAUI and C# that tracks a user's GPS coordinates in real-time, persists the location data locally using an SQLite database, and visualizes the accumulated data points as a custom location heat map.
🚀 Features
Real-time GPS Tracking: Utilizes native device geolocation APIs via .NET MAUI Essentials to fetch accurate coordinates.
Local Data Persistence: Uses an asynchronous SQLite database (sqlite-net-pcl) to efficiently log and store latitude, longitude, and timestamps.
Custom Heat Map Visualization: Extends the native .NET MAUI Maps control to aggregate coordinate densities and render them visually.
Background Lifecycle Management: Implements best practices for resource management to track locations seamlessly.
🛠️ Architecture & Technical Stack
Framework: .NET MAUI (.NET 8.0 / .NET 9.0)
Language: C# (following official Microsoft C# Coding Conventions)
Database: SQLite with Entity Framework Core or sqlite-net-pcl
Map Control: Microsoft.Maui.Controls.Maps
