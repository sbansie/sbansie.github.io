import { useEffect, useState } from "react";

export default function BlogpostForm({
    initialBlogpost,
    onSave,
    onCancel,
    busy
}) {
    const [titel, setTitel] = useState("");
    const [inhoud, setInhoud] = useState("");
    const [publicatiedatum, setPublicatiedatum] = useState("");

    useEffect(() => {
        if (initialBlogpost) {
            setTitel(initialBlogpost.titel ?? "");
            setInhoud(initialBlogpost.inhoud ?? "");

            if (initialBlogpost.publicatiedatum) {
                setPublicatiedatum(
                    new Date(initialBlogpost.publicatiedatum)
                        .toISOString()
                        .split("T")[0]
                );
            }
        } else {
            setTitel("");
            setInhoud("");
            setPublicatiedatum("");
        }
    }, [initialBlogpost]);

    function handleSubmit(event) {
        event.preventDefault();

        onSave({
            titel,
            inhoud,
            publicatiedatum
        });
    }

    return (
        <form onSubmit={handleSubmit}>
            <div>
                <label htmlFor="blogpost-titel">
                    Titel
                </label>

                <input
                    id="blogpost-titel"
                    value={titel}
                    onChange={(e) => setTitel(e.target.value)}
                    required
                />
            </div>

            <div>
                <label htmlFor="blogpost-inhoud">
                    Inhoud
                </label>

                <textarea
                    id="blogpost-inhoud"
                    value={inhoud}
                    onChange={(e) => setInhoud(e.target.value)}
                    required
                />
            </div>

            <div>
                <label htmlFor="blogpost-datum">
                    Publicatiedatum
                </label>

                <input
                    id="blogpost-datum"
                    type="date"
                    value={publicatiedatum}
                    onChange={(e) =>
                        setPublicatiedatum(e.target.value)
                    }
                    required
                />
            </div>

            <button type="submit" disabled={busy}>
                {busy ? "Bezig..." : "Opslaan"}
            </button>

            {onCancel && (
                <button
                    type="button"
                    onClick={onCancel}
                    disabled={busy}
                >
                    Annuleren
                </button>
            )}
        </form>
    );
}