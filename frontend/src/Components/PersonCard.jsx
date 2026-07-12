function PersonCard({ person, type, dark }) {
  const initials = person.fullName ? person.fullName.charAt(0).toUpperCase() : "?";

  const styles = {
    card: {
      background: dark ? "#2c2c2e" : "#f0ede8",
      border: dark ? "0.5px solid #3a3a3c" : "0.5px solid #e0ddd8",
      borderRadius: "12px",
      overflow: "hidden",
      cursor: "pointer",
    },
    imageWrapper: {
      width: "100%",
      aspectRatio: "2 / 3",
      background: dark ? "#3a3a3c" : "#e0ddd8",
      display: "flex",
      alignItems: "center",
      justifyContent: "center",
      overflow: "hidden",
    },
    image: {
      width: "100%",
      height: "100%",
      objectFit: "cover",
    },
    fallback: {
      fontSize: "40px",
      fontWeight: "600",
      color: dark ? "#666" : "#999",
    },
    info: {
      padding: "1.25rem",
    },
    name: {
      fontSize: "15px",
      fontWeight: "500",
      marginBottom: "6px",
      color: "var(--color-text-primary)",
    },
    meta: {
      fontSize: "13px",
      color: "var(--color-text-secondary)",
    },
  };

  return (
    <div style={styles.card}>
      <div style={styles.imageWrapper}>
        {person.posterUrl ? (
          <img src={person.posterUrl} alt={person.fullName} style={styles.image} />
        ) : (
          <span style={styles.fallback}>{initials}</span>
        )}
      </div>
      <div style={styles.info}>
        <div style={styles.name}>{person.fullName}</div>
        <div style={styles.meta}>Age: {person.age}</div>
      </div>
    </div>
  );
}

export default PersonCard;