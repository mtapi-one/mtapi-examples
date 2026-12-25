FROM python:3.12-slim
RUN pip install --no-cache-dir pmt4api && python -m pmt4api
COPY bot.py /app/bot.py
USER nobody
CMD ["python", "-u", "/app/bot.py"]
