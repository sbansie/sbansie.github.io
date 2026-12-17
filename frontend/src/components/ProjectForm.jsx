import { useEffect, useState } from "react";

export default function ProjectForm({
    initialProject,
    onSave,
    onCancel,
    busy
}) {
    const [titel, setTitel] = useState("");
    const [beschrijving, setBeschrijving] = useState("");
    const [categorie, setCategorie] = useState("");
    const [gitHubUrl, setGitHubUrl] = useState("");
    const [datum, setDatum] = useState("");

    useEffect(() => {
        if (initialProject) {
            setTitel(initialProject.titel ?? "");
            setBeschrijving(initialProject.beschrijving ?? "");
            setCategorie(initialProject.categorie ?? "");
            setGitHubUrl(initialProject.gitHubUrl ?? "");

            if (initialProject.datum) {
                setDatum(
                    new Date(initialProject.datum)
                        .toISOString()
                        .split("T")[0]
                );
            }
        } else {
            setTitel("");
            setBeschrijving("");
            setCategorie("");
            setGitHubUrl("");
            setDatum("");
        }
    }, [initialProject]);

    function handleSubmit(event) {
        event.preventDefault();

        onSave({
            titel,
            beschrijving,
            categorie,
            gitHubUrl,
            datum
        });
    }

    return (
        <form onSubmit={handleSubmit}>
            <div>
                <label htmlFor="project-titel">
                    Titel
                </label>

                <input
                    id="project-titel"
                    value={titel}
                    onChange={(e) =>
                        setTitel(e.target.value)
                    }
                    required
                />
            </div>

            <div>
                <label htmlFor="project-beschrijving">
                    Beschrijving
                </label>

                <textarea
                    id="project-beschrijving"
                    value={beschrijving}
                    onChange={(e) =>
                        setBeschrijving(e.target.value)
                    }
                    required
                />
            </div>

            <div>
                <label htmlFor="project-categorie">
                    Categorie
                </label>

                <input
                    id="project-categorie"
                    value={categorie}
                    onChange={(e) =>
                        setCategorie(e.target.value)
                    }
                    required
                />
            </div>

            <div>
                <label htmlFor="project-github">
                    GitHub URL
                </label>

                <input
                    id="project-github"
                    type="url"
                    value={gitHubUrl}
                    onChange={(e) =>
                        setGitHubUrl(e.target.value)
                    }
                />
            </div>

            <div>
                <label htmlFor="project-datum">
                    Datum
                </label>

                <input
                    id="project-datum"
                    type="date"
                    value={datum}
                    onChange={(e) =>
                        setDatum(e.target.value)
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