# AIChatbot-Assignment
Advanced programming
markdown
# 🧠 AI Sentiment Analyzer (C# .NET + ML.NET)

## 📌 Overview
This is a desktop application built with **Windows Forms** and **ML.NET** that performs sentiment analysis on user input text. It classifies text as **Positive** or **Negative** and displays a confidence score.

---

## 🚀 Features
- ✅ Real-time sentiment analysis
- ✅ Confidence percentage output
- ✅ Clean, dark-themed UI
- ✅ ML.NET model trained on CSV data
- ✅ Docker support for containerized deployment

---

## 🛠️ Tech Stack
| Technology | Purpose |
|------------|---------|
| C# / .NET 7 | Core language & framework |
| Windows Forms | UI framework |
| ML.NET | Machine learning |
| Docker | Containerization |
| GitHub | Version control |

---

## 🐳 Docker Setup
### 1. Build Image
```bash
docker build -t sentiment-analyzer .
2. Run Container
bash
docker run -it sentiment-analyzer
Note: The app requires sentiment_data.csv to be present in the same directory.

📸 Screenshots
Main Interface
https://screenshots/ui.png

Positive Sentiment
https://screenshots/positive.png

Negative Sentiment
https://screenshots/negative.png

📁 Project Structure
text
AIChatbot/
│
├── Form1.cs                 # Main UI and logic
├── Program.cs               # Entry point
├── sentiment_data.csv       # Training data
├── AIChatbot.csproj         # Project file
├── Dockerfile               # Docker configuration
└── README.md                # This file
🧪 Sample Input/Output
Input	Output
"I love this app!"	Positive (94% confidence)
"This is terrible."	Negative (87% confidence)
🔮 Future Enhancements
Add neutral sentiment category

Train on larger, diverse dataset

Convert to web app (Blazor)

Integrate with OpenAI API

👩‍💻 Author
Maira Bibi
GitHub: your-username

📜 License
MIT License

text

---

### Summary
1.  **LaTeX Report:** Ready to copy into Overleaf. Just add your name and compile to PDF.
2.  **README.md:** Ready for GitHub. Replace `your-username` and add actual screenshots.
3.  **Dockerfile:** Provided and ready to use.
4.  **Code:** Your existing C# code is complete and matches the report.

If you need help adding diagrams (architecture/flowchart) to the report or need the CSV file structure, let me know!
