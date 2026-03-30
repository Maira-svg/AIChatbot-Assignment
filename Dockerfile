FROM mcr.microsoft.com/dotnet/sdk:7.0

WORKDIR /app

COPY . .

RUN dotnet restore
RUN dotnet build -c Release -o out

WORKDIR /app/out

CMD ["dotnet", "AIChatbot.dll"]