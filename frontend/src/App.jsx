import { Link, Route, Routes } from "react-router";
import { useAuth } from "./auth/AuthContext";
import ProjectsPage from "./pages/ProjectsPage";
import ProjectPage from "./pages/ProjectPage";
import BlogpostsPage from "./pages/BlogpostsPage";
import BlogpostPage from "./pages/BlogpostPage";
import LoginPage from "./pages/LoginPage";
import RegisterPage from "./pages/RegisterPage";

function HomePage() {
    return (
        <section>
            <h2>Mijn portfolio</h2>
            <p>Welkom op mijn portfolio.</p>
        </section>
    );
}

function NotFoundPage() {
    return <h2>Pagina niet gevonden</h2>;
}

export default function App() {
    const { user, canEdit, logout } = useAuth();

    return (
        <>
            <header>
                <h1>Portfolio</h1>

                <nav>
                    <Link to="/">Home</Link>{" "}
                    <Link to="/projects">Projects</Link>{" "}
                    <Link to="/blogposts">Blogposts</Link>{" "}

                    {!user && (
                        <>
                            <Link to="/login">
                                Login
                            </Link>{" "}
                            <Link to="/register">
                                Registreren
                            </Link>
                        </>
                    )}

                    {user && (
                        <>
                            <span>
                                {" "}
                                {user.email}{" "}
                            </span>

                            {canEdit && (
                                <span>
                                    ({user.roles.join(", ")})
                                </span>
                            )}

                            <button onClick={logout}>
                                Uitloggen
                            </button>
                        </>
                    )}
                </nav>
            </header>

            <main>
                <Routes>
                    <Route
                        path="/"
                        element={<HomePage />}
                    />

                    <Route
                        path="/projects"
                        element={<ProjectsPage />}
                    />

                    <Route
                        path="/projects/:projectId"
                        element={<ProjectPage />}
                    />

                    <Route
                        path="/blogposts"
                        element={<BlogpostsPage />}
                    />

                    <Route
                        path="/blogposts/:blogpostId"
                        element={<BlogpostPage />}
                    />

                    <Route
                        path="/login"
                        element={<LoginPage />}
                    />

                    <Route
                        path="/register"
                        element={<RegisterPage />}
                    />

                    <Route
                        path="*"
                        element={<NotFoundPage />}
                    />
                </Routes>
            </main>

            <footer>
                <p>WPFW Portfolio</p>
            </footer>
        </>
    );
}