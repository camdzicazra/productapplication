// src/components/Notification.jsx
import './Notification.css';

export default function Notification({ message, type, onClose }) {
  if (!message) return null;

  return (
    <div className={`toast-notification ${type}`}>
      <span>{message}</span>
      <button onClick={onClose} className="toast-close">×</button>
    </div>
  );
}