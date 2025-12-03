import { useState } from 'react';
import Editor from '@monaco-editor/react';
import { Play, FileCode, AlertCircle, CheckCircle, Sparkles } from 'lucide-react';
import axios from '../api/axios';

interface AnalysisResult {
    isValid: boolean;
    diagnostics: string[];
    metrics: {
        linesOfCode: number;
        methodCount: number;
        classCount: number;
    };
    aiExplanation?: string;
    aiSuggestions?: string[];
}

export default function EditorPage() {
    const [code, setCode] = useState('using System;\n\npublic class HelloWorld\n{\n    public static void Main()\n    {\n        Console.WriteLine("Hello, World!");\n    }\n}');
    const [result, setResult] = useState<AnalysisResult | null>(null);
    const [loading, setLoading] = useState(false);

    const handleAnalyze = async () => {
        setLoading(true);
        try {
            const response = await axios.post('/analysis/analyze', { code });
            setResult(response.data);
        } catch (error) {
            console.error('Analysis failed:', error);
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="min-h-screen bg-gray-100">
            {/* Header */}
            <header className="bg-white shadow-sm border-b">
                <div className="max-w-7xl mx-auto px-4 py-4 flex items-center justify-between">
                    <div className="flex items-center gap-2">
                        <FileCode className="w-6 h-6 text-blue-600" />
                        <h1 className="text-2xl font-bold text-gray-800">DebugMe</h1>
                    </div>
                    <button
                        onClick={handleAnalyze}
                        disabled={loading}
                        className="flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-md hover:bg-blue-700 transition-colors disabled:opacity-50"
                    >
                        <Play className="w-4 h-4" />
                        {loading ? 'Analyzing...' : 'Analyze Code'}
                    </button>
                </div>
            </header>

            {/* Main Content */}
            <div className="max-w-7xl mx-auto p-4 grid grid-cols-1 lg:grid-cols-2 gap-4 h-[calc(100vh-80px)]">
                {/* Editor Panel */}
                <div className="bg-white rounded-lg shadow-md overflow-hidden">
                    <div className="bg-gray-800 text-white px-4 py-2 font-semibold">
                        Code Editor
                    </div>
                    <Editor
                        height="calc(100vh - 160px)"
                        defaultLanguage="csharp"
                        value={code}
                        onChange={(value) => setCode(value || '')}
                        theme="vs-dark"
                        options={{
                            minimap: { enabled: false },
                            fontSize: 14,
                        }}
                    />
                </div>

                {/* Results Panel */}
                <div className="bg-white rounded-lg shadow-md overflow-hidden">
                    <div className="bg-gray-800 text-white px-4 py-2 font-semibold">
                        Analysis Results
                    </div>
                    <div className="p-4 overflow-y-auto h-[calc(100vh-160px)]">
                        {!result ? (
                            <div className="text-center text-gray-500 mt-8">
                                <FileCode className="w-16 h-16 mx-auto mb-4 opacity-50" />
                                <p>Click "Analyze Code" to see results</p>
                            </div>
                        ) : (
                            <div className="space-y-4">
                                {/* Status */}
                                <div className={`flex items-center gap-2 p-3 rounded-md ${result.isValid ? 'bg-green-100 text-green-800' : 'bg-red-100 text-red-800'}`}>
                                    {result.isValid ? (
                                        <CheckCircle className="w-5 h-5" />
                                    ) : (
                                        <AlertCircle className="w-5 h-5" />
                                    )}
                                    <span className="font-semibold">
                                        {result.isValid ? 'Code is valid!' : 'Code has errors'}
                                    </span>
                                </div>

                                {/* AI Explanation */}
                                {result.aiExplanation && (
                                    <div className="bg-gradient-to-r from-purple-50 to-blue-50 p-4 rounded-md border border-purple-200">
                                        <div className="flex items-center gap-2 mb-2">
                                            <Sparkles className="w-5 h-5 text-purple-600" />
                                            <h3 className="font-semibold text-gray-800">AI Explanation</h3>
                                        </div>
                                        <p className="text-sm text-gray-700 whitespace-pre-wrap">{result.aiExplanation}</p>
                                    </div>
                                )}

                                {/* Metrics */}
                                <div className="bg-gray-50 p-4 rounded-md">
                                    <h3 className="font-semibold mb-3 text-gray-800">Metrics</h3>
                                    <div className="grid grid-cols-3 gap-4">
                                        <div className="text-center">
                                            <div className="text-2xl font-bold text-blue-600">
                                                {result.metrics.linesOfCode}
                                            </div>
                                            <div className="text-sm text-gray-600">Lines</div>
                                        </div>
                                        <div className="text-center">
                                            <div className="text-2xl font-bold text-purple-600">
                                                {result.metrics.methodCount}
                                            </div>
                                            <div className="text-sm text-gray-600">Methods</div>
                                        </div>
                                        <div className="text-center">
                                            <div className="text-2xl font-bold text-green-600">
                                                {result.metrics.classCount}
                                            </div>
                                            <div className="text-sm text-gray-600">Classes</div>
                                        </div>
                                    </div>
                                </div>

                                {/* AI Suggestions */}
                                {result.aiSuggestions && result.aiSuggestions.length > 0 && (
                                    <div className="bg-gradient-to-r from-blue-50 to-cyan-50 p-4 rounded-md border border-blue-200">
                                        <div className="flex items-center gap-2 mb-2">
                                            <Sparkles className="w-5 h-5 text-blue-600" />
                                            <h3 className="font-semibold text-gray-800">AI Suggestions</h3>
                                        </div>
                                        <ul className="space-y-2">
                                            {result.aiSuggestions.map((suggestion, index) => (
                                                <li key={index} className="text-sm text-gray-700 flex gap-2">
                                                    <span className="text-blue-600 font-bold">{index + 1}.</span>
                                                    <span>{suggestion}</span>
                                                </li>
                                            ))}
                                        </ul>
                                    </div>
                                )}

                                {/* Diagnostics */}
                                {result.diagnostics.length > 0 && (
                                    <div className="bg-gray-50 p-4 rounded-md">
                                        <h3 className="font-semibold mb-3 text-gray-800">Diagnostics</h3>
                                        <div className="space-y-2">
                                            {result.diagnostics.map((diagnostic, index) => (
                                                <div key={index} className="text-sm text-gray-700 bg-white p-2 rounded border-l-4 border-red-500">
                                                    {diagnostic}
                                                </div>
                                            ))}
                                        </div>
                                    </div>
                                )}
                            </div>
                        )}
                    </div>
                </div>
            </div>
        </div>
    );
}
