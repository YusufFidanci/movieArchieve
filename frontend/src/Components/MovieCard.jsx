import { useState, useRef } from "react";
import { Link } from "react-router-dom";

function MovieCard({ movie, dark }) {
    const [hovered, setHovered] = useState(false);

    const timerRef = useRef(null);

    function handleEnter() {
        timerRef.current = setTimeout(() => setHovered(true), 700);
    }

    function handleLeave() {
        clearTimeout(timerRef.current);
        setHovered(false);
    }

    function getEmbedUrl(url) {
        if (!url) return null;
        const match = url.match(/(?:https?:\/\/)?(?:www\.)?(?:youtube\.com\/watch\?v=|youtu\.be\/)([a-zA-Z0-9_-]+)/);
        const videoId = match ? match[1] : null;
        return videoId ? `https://www.youtube.com/embed/${videoId}?autoplay=1&mute=1` : null;
    }
    
    const embedUrl = getEmbedUrl(movie.trailerUrl);

    const styles = {
        card: {
            background: dark ? "#2c2c2e" : "#f0ede8",
            border: dark ? "0.5px solid #3a3a3c" : "0.5px solid #e0ddd8",
            borderRadius: "12px",
            overflow: "hidden",
            cursor: "pointer",
            textDecoration: "none",
            display: "block",
            alignSelf: "start",
            transform: hovered ? "scale(1.15)" : "scale(1)",
            transition: "transform 0.35s ease",
            transformOrigin: "center",
            zIndex: hovered ? 10 : 1,
            position: "relative"
        },
        media: {
            width: "100%",
            height: hovered ? "180px" : "500px",
            background: "#000",
            position: "relative",
            overflow: "hidden",
            transition: "height 0.35s ease"
        },
        poster: { width: "100%", height: "100%", objectFit: "cover", display: "block" },
        info: { padding: "0.85rem 1rem" },
        title: { fontSize: "15px", fontWeight: "500", color: dark ? "#f5f5f5" : "#1c1c1e", marginBottom: "4px" },
        sub: { fontSize: "12px", color: dark ? "#a1a1a6" : "#6e6e73" }
    };

    return (
        <div
            onMouseEnter={handleEnter}
            onMouseLeave={handleLeave}
            style={{ position: "relative" }}
        >
            <Link to={`/movie/${movie.movieID}`} style={styles.card}>
                <div style={styles.media}>
                    {hovered && embedUrl ? (
                        <iframe
                            src={embedUrl}
                            title={movie.title}
                            frameBorder="0"
                            allow="autoplay; encrypted-media"
                            style={{ width: "100%", height: "100%", border: "none", display: "block" }}
                        />
                    ) : (
                        movie.posterUrl
                            ? <img src={movie.posterUrl} alt={movie.title} style={styles.poster} />
                            : <div style={{ ...styles.poster, display: "flex", alignItems: "center", justifyContent: "center", color: "#666", fontSize: "13px" }}>No poster</div>
                    )}
                </div>
                {!hovered && (
                    <div style={styles.info}>
                        <div style={styles.title}>{movie.title}</div>
                        <div style={styles.sub}>{new Date(movie.releaseDate).getFullYear()} · {movie.runtimeMinutes} min · {movie.rating}</div>
                    </div>
                )}
            </Link>
        </div>
    );


}

export default MovieCard;