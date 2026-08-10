import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";
import { useState, useEffect} from "react";
import Sidebar from "./Components/Sidebar";
import HomePage from "./Pages/HomePage";
import MoviePage from "./Pages/MoviePage";
import MovieDetail from "./Pages/MovieDetail";
import ActorPage from "./Pages/ActorPage";
import ActorDetail from "./Pages/ActorDetail";
import Director from "./Pages/DirectorPage";
import DirectorDetail from "./Pages/DirectorDetail";
import Login from "./Pages/Login";
import AdminPage from "./Pages/AdminPage";

function RequireAuth({ children }) {
    const user = localStorage.getItem("user");
    return user ? children : <Navigate to="/login" replace />;
}

function App() {
    const [dark, setDark] = useState(false);
    const [sidebarOpen, setSidebarOpen] = useState(false);

    useEffect(() => {
        document.body.style.background = dark ? "#1c1c1e" : "#f5f5f5";
    }, [dark]);

    useEffect(() => {

    }, [])

    return (
        <BrowserRouter>
            <Sidebar dark={dark} setDark={setDark} open={sidebarOpen} setOpen={setSidebarOpen} />
            <div style={{ 
              marginLeft: sidebarOpen ? "180px" : "52px", 
              transition: "margin-left 0.25s ease",
              width: sidebarOpen ? "calc(100% - 180px)" : "calc(100% - 52px)"
              }}>

                <Routes>
                <Route path="/login" element={<Login dark={dark} />} />
                <Route path="/" element={<RequireAuth><HomePage dark={dark} /></RequireAuth>} />
                <Route path="/movies" element={<RequireAuth><MoviePage dark={dark} /></RequireAuth>} />
                <Route path="/movies/:id" element={<RequireAuth><MovieDetail dark={dark} /></RequireAuth>} />
                <Route path="/actors" element={<RequireAuth><ActorPage dark={dark} /></RequireAuth>} />
                <Route path="/actors/:id" element={<RequireAuth><ActorDetail dark={dark} /></RequireAuth>} />
                <Route path="/directors" element={<RequireAuth><Director dark={dark} /></RequireAuth>} />
                <Route path="/directors/:id" element={<RequireAuth><DirectorDetail dark={dark} /></RequireAuth>} />
                <Route path="/admin" element={<RequireAuth><AdminPage dark={dark} /></RequireAuth>} />
              </Routes>
            </div>
        </BrowserRouter>
    );
}

export default App;