// Tailwind Play CDN configuration for the shared Admin CRUD scripts.
//
// This file must load immediately after the Play CDN script in the view:
// the CDN creates the "tailwind" global, and the classes listed here are
// added only by JavaScript at runtime (Tabulator rows, empty state, toasts),
// so the CDN has them generated before the first row is drawn.

// @ts-ignore -- "tailwind" is the global created by the Play CDN script loaded above.
tailwind.config = { safelist: ["bg-gray-100", "bg-green-100", "bg-red-100", "bg-white", "block", "border-gray-100", "border-gray-300", "flex-shrink-0", "focus:outline-none", "focus:ring-2", "focus:ring-blue-500", "focus:ring-offset-2", "font-medium", "h-12", "h-3.5", "h-4", "h-5", "h-6", "h-7", "h-8", "hover:bg-gray-100", "hover:bg-gray-50", "hover:text-blue-600", "hover:text-gray-600", "hover:text-gray-700", "inline-flex", "items-center", "items-start", "justify-center", "leading-5", "ml-2", "ml-3", "mt-0.5", "mt-1", "mt-3", "mt-4", "pl-4", "pr-2", "px-2", "px-4", "py-1", "py-2", "py-3", "rounded", "rounded-full", "rounded-lg", "rounded-md", "shadow-lg", "shadow-sm", "text-blue-600", "text-gray-400", "text-gray-500", "text-gray-600", "text-gray-700", "text-gray-800", "text-green-600", "text-green-800", "text-red-600", "text-sm", "text-xs", "w-12", "w-3.5", "w-4", "w-5", "w-6", "w-80"] };
