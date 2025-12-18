# SYOS POS – Billing & Inventory Management System

An automated billing and stock management system for Synex Outlet Store (SYOS), Colombo, built with clean architecture, SOLID principles, and key design patterns.

## Overview

SYOS POS replaces manual billing and stock handling with an integrated system that supports both in-store and online sales. It automates billing, manages inventory in real time, and generates reports for better decision-making.

## Key Features

- Automated billing with discounts, totals, and change calculation  
- Real-time inventory tracking with batch-wise and expiry-based stock handling  
- Separate but synchronized inventories for in-store and online sales  
- Customer registration, order history, and bill retrieval by serial number  
- Reports for daily sales, stock levels, reshelving counts, and reorder alerts

## Architecture

The system follows Clean Architecture with clear separation between core business logic, application services, and infrastructure. It uses SOLID principles and patterns such as Facade, DTO, Table Data Gateway, Factory Method, Command, Null Object, Object Pool, Singleton, Builder, and Template Method.

## Core Modules

- Billing and invoicing  
- Inventory and stock control  
- Online store and customer orders  
- Reporting and analytics  
- Customer management
