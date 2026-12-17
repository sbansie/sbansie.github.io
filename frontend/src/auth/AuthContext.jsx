import { createContext, useContext, useEffect, useState } from "react";
import * as authApi from "../api/auth";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
    const [user, setUser] = useState(null);
    const [loading, setLoading] = useState(true);

    async function refreshUser() {
        try {
            const currentUser = await authApi.getMe();
            setUser(currentUser);
        } catch {
            setUser(null);
        } finally {
            setLoading(false);
        }
    }

    async function login(credentials) {
        await authApi.login(credentials);
        await refreshUser();
    }

    async function register(credentials) {
        await authApi.register(credentials);
    }

    async function logout() {
        await authApi.logout();
        setUser(null);
    }

    useEffect(() => {
        refreshUser();
    }, []);

    const canEdit =
        user?.roles?.some(role =>
            ["Editor", "Admin"].includes(role)
        ) ?? false;

    return (
        <AuthContext.Provider
            value={{
                user,
                loading,
                canEdit,
                login,
                register,
                logout,
                refreshUser
            }}
        >
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    return useContext(AuthContext);
}