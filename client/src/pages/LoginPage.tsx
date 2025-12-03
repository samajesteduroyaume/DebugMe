import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import axios from '../api/axios';

export default function LoginPage() {
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [isRegister, setIsRegister] = useState(false);
    const [error, setError] = useState('');
    const navigate = useNavigate();

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setError('');

        try {
            const endpoint = isRegister ? '/auth/register' : '/auth/login';
            const response = await axios.post(endpoint, { email, password });

            if (!isRegister) {
                localStorage.setItem('token', response.data.token);
                navigate('/editor');
            } else {
                setIsRegister(false);
                setError('Registration successful! Please login.');
            }
        } catch (err: any) {
            setError(err.response?.data?.message || 'An error occurred');
        }
    };

    return (
        <div className="min-h-screen bg-gradient-to-br from-blue-500 to-purple-600 flex items-center justify-center p-4">
            <div className="bg-white rounded-lg shadow-xl p-8 w-full max-w-md">
                <h1 className="text-3xl font-bold text-center mb-6 text-gray-800">
                    DebugMe
                </h1>
                <h2 className="text-xl text-center mb-6 text-gray-600">
                    {isRegister ? 'Create Account' : 'Sign In'}
                </h2>

                {error && (
                    <div className={`mb-4 p-3 rounded ${error.includes('successful') ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
                        {error}
                    </div>
                )}

                <form onSubmit={handleSubmit} className="space-y-4">
                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">
                            Email
                        </label>
                        <input
                            type="email"
                            value={email}
                            onChange={(e) => setEmail(e.target.value)}
                            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                            required
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">
                            Password
                        </label>
                        <input
                            type="password"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
                            required
                            minLength={6}
                        />
                    </div>

                    <button
                        type="submit"
                        className="w-full bg-blue-600 text-white py-2 rounded-md hover:bg-blue-700 transition-colors font-medium"
                    >
                        {isRegister ? 'Register' : 'Login'}
                    </button>
                </form>

                <button
                    onClick={() => {
                        setIsRegister(!isRegister);
                        setError('');
                    }}
                    className="w-full mt-4 text-blue-600 hover:text-blue-700 text-sm"
                >
                    {isRegister ? 'Already have an account? Sign in' : "Don't have an account? Register"}
                </button>
            </div>
        </div>
    );
}
