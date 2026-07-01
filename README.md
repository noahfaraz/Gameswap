# 🎮 GameSwap

## Overview

With the growing cost of games in many countries, hoping to play different games seems to be a luxury. This is the main problem we had in mind when developing this system.

**GameSwap** was developed to address this problem by providing a centralized platform where users can discover games, share reviews, save titles of interest, and launch trades for games they own with whatever they wished to play in their locality. The project demonstrates the development of a full-stack web application with user authentication, database integration, and dynamic content management.

This project was completed as a part of our Software Engineering course at FAST NUCES Islamabad (2026)

---

# Features

### 👤 User Authentication

* User registration and login system
* Session-based authentication
* Persistent user profiles

---

### 🎮 Game Library

Users can browse a growing catalog of games containing:

* Game title
* Genre
* Platform
* Description
* Cover image

Administrators can add new games to the platform, achieved by the sytem granting role based priviliges to admins.

---

### ⭐ Rating & Review System

Players can share their experience by:

* Rating games
* Writing reviews
* Viewing community ratings
* Displaying average ratings for each game

---

### Game Trades

Users can launch trades for games they wish to play.

The user launches trades by providing:

* Game they own
* Game they wish to play
* Their locality/city

The original user who posted the trade can then accept trade offer that they recieve from other users

### ❤️ Save Games

Users can save games to their personal collection for quick access later.

The profile page maintains a personalized list of saved games, making it easier to keep track of titles they are interested in.

---

### 👤 User Profile

Each user has a dedicated profile page that displays:

* Saved games
* Submitted reviews
* Personal activity

---

# Technology Stack

* **ASP.NET Core MVC**
* **C#**
* **Entity Framework Core**
* **SQL Database**
* **HTML5**
* **CSS3**
* **JavaScript**

---

# Project Structure

```
Controllers/
│── AccountController
│── GamesController
│── HomeController
│── ProfileController
│── ReviewController

Models/
│── User
│── Game
│── Review
│── SavedGame

Data/
│── GameSwapContext

Views/
│── MVC Views

wwwroot/
│── Static assets
```

---

# Key Functionalities

* Secure user registration and login
* Session management
* CRUD operations for game listings
* Image upload support
* Community review system
* Average game rating calculation
* Personal game collections
* MVC architecture following separation of concerns

---

# Learning Outcomes

This project strengthened my understanding of:

* ASP.NET Core MVC architecture
* Database design and Entity Framework
* User authentication and session management
* CRUD application development
* File upload handling
* Relational database interactions
* Building scalable web applications using the MVC design pattern

---

# Future Improvements

Potential enhancements include:

* Real-time messaging
* Advanced search and filtering
* Recommendation engine
* User-to-user trading history
* Responsive mobile interface
* Email verification and password recovery

---

