import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";

function AdminPage({ dark }) {
    const navigate = useNavigate();
    const [tab, setTab] = useState("movies");
    const [movies, setMovies] = useState([]);
    const [form, setForm] = useState({
        title: "",
        overview: "",
        releaseDate: "",
        runtimeMinutes: "",
        rating: "",
        directorID: "",
        languageID: "",
        trailerUrl: "",
        posterUrl: ""
    });

    useEffect(() => {
        const stored = localStorage.getItem("user");
        if (!stored) {
            navigate("/login");
            return;
        }
        const parsed = JSON.parse(stored);
        if (parsed.role !== "admin") {
            navigate("/");
        }
    }, [navigate]);

    useEffect(() => {
        if (tab === "movies") loadMovies();
    }, [tab]);

    function loadMovies() {
        fetch("http://localhost:8080/api/movieApi")
            .then(res => res.json())
            .then(data => setMovies(data))
            .catch(err => console.log(err));
    }

    function handleChange(e) {
        setForm({ ...form, [e.target.name]: e.target.value });
    }

    function addMovie() {
        fetch("http://localhost:8080/api/movieApi", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                title: form.title,
                overview: form.overview,
                releaseDate: form.releaseDate,
                runtimeMinutes: form.runtimeMinutes ?parseInt(form.runtimeMinutes) : null,
                rating: form.rating ?parseFloat(form.rating) : null,
                directorID: form.directorID ? parseInt(form.directorID) : null,
                languageID: form.languageID ? parseInt(form.languageID) : null,
                trailerUrl: form.trailerUrl,
                posterUrl: form.posterUrl
            })
        })
            .then(res => res.json())
            .then(() => {
                setForm({ title: "", overview: "", releaseDate: "", runtimeMinutes: "", rating: "", directorID: "", languageID: "", trailerUrl: "", posterUrl:"" });
                loadMovies();
            })
            .catch(err => console.log(err));
    }

    function deleteMovie(id) {
        fetch("http://localhost:8080/api/movieApi/" + id, { method: "DELETE" })
            .then(() => loadMovies())
            .catch(err => console.log(err));
    }

    const stored = localStorage.getItem("user");
    const user = stored ? JSON.parse(stored) : null;

    if (!user || user.role !== "admin") return null;

    const styles = {
        main: { padding: "2rem", maxWidth: "960px", minHeight: "100vh" },
        title: { fontSize: "20px", fontWeight: "600", color: dark ? "#f5f5f5" : "#1c1c1e", marginBottom: "1rem" },
        text: { fontSize: "14px", color: dark ? "#f5f5f5" : "#1c1c1e" },
        tabBar: { display: "flex", gap: "0.5rem", marginBottom: "1.5rem", borderBottom: dark ? "1px solid #333" : "1px solid #ddd" },
        tabBtn: (active) => ({
            padding: "0.5rem 1rem",
            fontSize: "14px",
            cursor: "pointer",
            border: "none",
            background: "transparent",
            color: active ? (dark ? "#f5f5f5" : "#1c1c1e") : (dark ? "#888" : "#888"),
            borderBottom: active ? (dark ? "2px solid #f5f5f5" : "2px solid #1c1c1e") : "2px solid transparent",
            fontWeight: active ? "600" : "400"
        }),
        input: {
            display: "block",
            width: "100%",
            padding: "0.5rem",
            marginBottom: "0.5rem",
            fontSize: "14px",
            background: dark ? "#1c1c1e" : "#fff",
            color: dark ? "#f5f5f5" : "#1c1c1e",
            border: dark ? "1px solid #333" : "1px solid #ddd",
            borderRadius: "6px",
            boxSizing: "border-box"
        },
        addBtn: {
            padding: "0.5rem 1rem",
            fontSize: "14px",
            cursor: "pointer",
            background: dark ? "#f5f5f5" : "#1c1c1e",
            color: dark ? "#1c1c1e" : "#f5f5f5",
            border: "none",
            borderRadius: "6px",
            marginBottom: "1.5rem"
        },
        row: {
            display: "flex",
            justifyContent: "space-between",
            alignItems: "center",
            padding: "0.5rem 0",
            borderBottom: dark ? "1px solid #333" : "1px solid #eee",
            fontSize: "14px",
            color: dark ? "#f5f5f5" : "#1c1c1e"
        },
        delBtn: {
            padding: "0.25rem 0.75rem",
            fontSize: "13px",
            cursor: "pointer",
            background: "transparent",
            color: "#e5484d",
            border: "1px solid #e5484d",
            borderRadius: "6px"
        }
    };

    return (
        <div style={styles.main}>
            <p style={styles.title}>Admin Panel</p>
            <p style={styles.text}>Welcome, {user.username}.</p>

            <div style={styles.tabBar}>
                <button style={styles.tabBtn(tab === "stats")} onClick={() => setTab("stats")}>Statistics</button>
                <button style={styles.tabBtn(tab === "users")} onClick={() => setTab("users")}>Users</button>
                <button style={styles.tabBtn(tab === "movies")} onClick={() => setTab("movies")}>Movies</button>
            </div>

            {tab === "stats" && (
                <p style={styles.text}>Statistics tab coming soon.</p>
            )}

            {tab === "users" && (
                <p style={styles.text}>User management tab coming soon.</p>
            )}

            {tab === "movies" && (
                <div>
                    <input style={styles.input} name="title" placeholder="Title" value={form.title} onChange={handleChange} />
                    <input style={styles.input} name="overview" placeholder="Overview" value={form.overview} onChange={handleChange} />
                    <input style={styles.input} name="releaseDate" placeholder="Release date (YYYY-MM-DD)" value={form.releaseDate} onChange={handleChange} />
                    <input style={styles.input} name="runtimeMinutes" placeholder="Runtime (minutes)" value={form.runtimeMinutes} onChange={handleChange} />
                    <input style={styles.input} name="rating" placeholder="Rating" value={form.rating} onChange={handleChange} />
                    <input style={styles.input} name="directorID" placeholder="Director ID" value={form.directorID} onChange={handleChange} />
                    <input style={styles.input} name="languageID" placeholder="Language ID" value={form.languageID} onChange={handleChange} />
                    <input style={styles.input} name="trailerUrl" placeholder="trailerUrl" value={form.trailerUrl} onChange={handleChange} />
                    <input style={styles.input} name="posterUrl" placeholder="posterUrl" value={form.posterUrl} onChange={handleChange} />

                    <button style={styles.addBtn} onClick={addMovie}>Add Movie</button>

                    {movies.map(m => (
                        <div key={m.movieID} style={styles.row}>
                            <span>{m.movieID} — {m.title}</span>
                            <button style={styles.delBtn} onClick={() => deleteMovie(m.movieID)}>Delete</button>
                        </div>
                    ))}
                </div>
            )}
        </div>
    );
}

export default AdminPage;