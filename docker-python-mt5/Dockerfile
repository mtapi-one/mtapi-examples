FROM python:3.12-slim
RUN pip install --no-cache-dir pmt5api && python -m pmt5api
COPY bot.py /app/bot.py
USER nobody
CMD ["python", "-u", "/app/bot.py"]
