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
    const [stats, setStats] = useState(null);
    const [users, setUsers] = useState([]);
    const [userForm, setUserForm] = useState({
        username: "",
        email: "",
        passwordHash: ""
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
        if (tab === "stats") loadStats();
    }, [tab]);

    function loadStats() {
        fetch("http://localhost:8080/api/statsApi")
            .then(res => res.json())
            .then(data => setStats(data))
            .catch(err => console.log(err));
    }

    useEffect(() => {
        if (tab === "users") loadUsers();
    }, [tab]);

    function loadUsers() {
        fetch("http://localhost:8080/api/userApi")
            .then(res => res.json())
            .then(data => setUsers(data))
            .catch (err => console.log(err));
    }


    function addUser() {
        fetch("http://localhost:8080/api/userApi", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                username: userForm.username,
                email: userForm.email,
                passwordHash: userForm.passwordHash
            })
        })
            .then(res => res.json())
            .then(() => {
                setUserForm({ username: "", email: "", passwordHash: "" });
                loadUsers();
            })
            .catch(err => console.log(err));
    }

    function deleteUser(id) {
        fetch("http://localhost:8080/api/userApi/" + id, { method: "DELETE" })
            .then(() => loadUsers())
            .catch(err => console.log(err));
    }

    function toggleRole(u) {
        const newRole = u.role === "admin" ? "user" : "admin";
        fetch(`http://localhost:8080/api/userApi/${u.userID}/role`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ role: newRole })
        })
            .then(res => res.json())
            .then(() => loadUsers())
            .catch(err => console.log(err));
    }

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
    function handleUserFormChange(e) {
        setUserForm({ ...userForm, [e.target.name]: e.target.value });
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
        },
        roleBtn: {
            padding: "0.25rem 0.75rem",
            fontSize: "13px",
            cursor: "pointer",
            background: "transparent",
            color: dark ? "#5b9dd9" : "#1a6fb0",
            border: dark ? "1px solid #5b9dd9" : "1px solid #1a6fb0",
            borderRadius: "6px",
            marginRight: "0.5rem"
        },
        statCard: {
            padding: "1.25rem",
            borderRadius: "8px",
            background: dark ? "#1c1c1e" : "#fff",
            border: dark ? "1px solid #333" : "1px solid #ddd",
            textAlign: "center"
        },
        statNumber: {
            fontSize: "28px",
            fontWeight: "700",
            color: dark ? "#f5f5f5" : "#1c1c1e"
        },
        statLabel: {
            fontSize: "13px",
            color: "#888",
            marginTop: "4px"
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
                stats ? (
                    <div style={styles.statsGrid}>
                        <div style={styles.statCard}>
                            <div style={styles.statNumber}>{stats.movieCount}</div>
                            <div style={styles.statLabel}>Movies</div>
                        </div>
                        <div style={styles.statCard}>
                            <div style={styles.statNumber}>{stats.userCount}</div>
                            <div style={styles.statLabel}>Users</div>
                        </div>
                        <div style={styles.statCard}>
                            <div style={styles.statNumber}>{stats.actorCount}</div>
                            <div style={styles.statLabel}>Actors</div>
                        </div>
                        <div style={styles.statCard}>
                            <div style={styles.statNumber}>{stats.directorCount}</div>
                            <div style={styles.statLabel}>Directors</div>
                        </div>
                    </div>
                ) : (
                    <p style={styles.text}>Loading statistics...</p>
                )
            )}

            {tab === "users" && (
                <div>
                    <input style={styles.input} name="username" placeholder="Username" value={userForm.username} onChange={handleUserFormChange} />
                    <input style={styles.input} name="email" placeholder="Email" value={userForm.email} onChange={handleUserFormChange} />
                    <input style={styles.input} name="passwordHash" placeholder="Password" value={userForm.passwordHash} onChange={handleUserFormChange} />

                    <button style={styles.addBtn} onClick={addUser}>Add User</button>

                    {users.map(u => (
                        <div key={u.userID} style={styles.row}>
                            <span>{u.userID} — {u.username} ({u.role})</span>
                            <div>
                                <button style={styles.roleBtn} onClick={() => toggleRole(u)}>
                                    {u.role === "admin" ? "Make User" : "Make Admin"}
                                </button>
                                <button style={styles.delBtn} onClick={() => deleteUser(u.userID)}>Delete</button>
                            </div>
                        </div>
                    ))}
                </div>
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