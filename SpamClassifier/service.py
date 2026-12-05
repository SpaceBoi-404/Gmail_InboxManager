from fastapi import FastAPI
from pydantic import BaseModel
from transformers import pipeline

app = FastAPI()

classifier = pipeline(
    "zero-shot-classification",
    model="MoritzLaurer/mDeBERTa-v3-base-xnli-multilingual-nli-2mil7",
)

LABEL_MAP = {
    "SPAM": "unwanted spam or bulk junk message",
    "PHISHING": "phishing attempt to steal passwords, logins, or sensitive data",
    "ADVERTISEMENT": "newsletter, promotion, commercial offer, or advertisement",
    "NORMAL": "normal personal or business email",
}

CANDIDATE_LABELS = list(LABEL_MAP.values())
REVERSE_MAP = {v: k for k, v in LABEL_MAP.items()}
UNWANTED_KEYS = {"SPAM", "PHISHING", "ADVERTISEMENT"}


class ScanRequest(BaseModel):
    text: str
    meta_score: float = 0.0
    threshold: float = 0.65


@app.post("/classify")
def classify_mail(req: ScanRequest):
    res = classifier(
        req.text,
        candidate_labels=CANDIDATE_LABELS,
        hypothesis_template="This email is a {}.",
    )

    scores_by_category = {
        REVERSE_MAP[label]: float(score)
        for label, score in zip(res["labels"], res["scores"])
    }

    top_category = max(scores_by_category, key=scores_by_category.get)

    unwanted_model_score = sum(
        scores_by_category.get(k, 0.0) for k in UNWANTED_KEYS
    )

    final_score = round(
        min(1.0, req.meta_score * 0.35 + unwanted_model_score * 0.65),
        3,
    )

    effective_category = top_category
    if final_score >= req.threshold and top_category == "NORMAL":
        effective_category = "PHISHING" if req.meta_score >= 0.45 else "SPAM"

    return {
        "category": effective_category,
        "model_category": top_category,
        "is_unwanted": final_score >= req.threshold,
        "final_score": final_score,
        "model_unwanted_score": round(unwanted_model_score, 3),
        "meta_score": round(req.meta_score, 3),
        "breakdown": {k: round(v, 3) for k, v in scores_by_category.items()},
    }