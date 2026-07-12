import { useState } from "react";
import { useNavigate } from "react-router-dom";

function Login({ dark }) {
    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");

    const navigate = useNavigate();

    const handleLogin = () => {
        setError("");

        if (!username || !password) {
            setError("Username and password are required.");
            return;
        }

        fetch("http://localhost:8080/api/userApi/login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ username: username, password: password })
        })
            .then(res => {
                if (!res.ok) {
                    throw new Error("Invalid username or password.");
                }
                return res.json();
            })
            .then(data => {
                localStorage.setItem("user", JSON.stringify(data));
                if (data.role === "admin") {
                    navigate("/admin");
                } else {
                    navigate("/");
                }
            })
            .catch(err => {
                setError(err.message);
            });
    };

    const styles = {
        main: { display: "flex", justifyContent: "center", alignItems: "center", minHeight: "100vh", padding: "2rem" },
        card: { background: dark ? "#2c2c2e" : "#f0ede8", border: dark ? "0.5px solid #3a3a3c" : "0.5px solid #e0ddd8", borderRadius: "12px", padding: "2rem", width: "100%", maxWidth: "360px" },
        title: { fontSize: "20px", fontWeight: "600", color: dark ? "#f5f5f5" : "#1c1c1e", marginBottom: "1.5rem", textAlign: "center" },
        label: { fontSize: "13px", fontWeight: "500", color: dark ? "#f5f5f5" : "#1c1c1e", marginBottom: "6px", display: "block" },
        input: { width: "100%", padding: "0.65rem 0.85rem", fontSize: "14px", borderRadius: "8px", border: dark ? "0.5px solid #3a3a3c" : "0.5px solid #e0ddd8", background: dark ? "#1c1c1e" : "#ffffff", color: dark ? "#f5f5f5" : "#1c1c1e", marginBottom: "1rem", boxSizing: "border-box", outline: "none" },
        button: { width: "100%", padding: "0.7rem", fontSize: "14px", fontWeight: "500", borderRadius: "8px", border: "none", background: dark ? "#f5f5f5" : "#1c1c1e", color: dark ? "#1c1c1e" : "#f5f5f5", cursor: "pointer", marginTop: "0.5rem" },
        error: { fontSize: "13px", color: "#e5484d", marginBottom: "1rem", textAlign: "center" }
    };

    return (
        <div style={styles.main}>
            <div style={styles.card}>
                <p style={styles.title}>Sign In</p>

                {error && <p style={styles.error}>{error}</p>}

                <label style={styles.label}>Username</label>
                <input
                    style={styles.input}
                    value={username}
                    onChange={e => setUsername(e.target.value)}
                    placeholder="Enter your username"
                />

                <label style={styles.label}>Password</label>
                <input
                    style={styles.input}
                    type="password"
                    value={password}
                    onChange={e => setPassword(e.target.value)}
                    placeholder="Enter your password"
                    onKeyDown={e => { if (e.key === "Enter") handleLogin(); }}
                />

                <button style={styles.button} onClick={handleLogin}>
                    Sign In
                </button>
            </div>
        </div>
    );
}

export default Login;