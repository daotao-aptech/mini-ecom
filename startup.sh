#!/bin/bash

echo "Starting mini-ecom backend server..."
cd Server
dotnet run &
SERVER_PID=$!
cd ..

echo "Starting mini-ecom frontend client..."
cd Client
dotnet run &
CLIENT_PID=$!
cd ..

echo "Waiting for servers to start up (10 seconds)..."
sleep 10

echo "mini-ecom application started."
echo "Backend server PID: $SERVER_PID"
echo "Frontend client PID: $CLIENT_PID"
echo "You can access the application at: http://localhost:5178"
echo "To stop the servers, run: kill $SERVER_PID $CLIENT_PID"
