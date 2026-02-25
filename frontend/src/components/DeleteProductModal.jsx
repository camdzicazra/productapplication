// src/components/DeleteProductModal.jsx
import './Modal.css';

export default function DeleteProductModal({ isOpen, onClose, onConfirm, product }) {
  if (!isOpen || !product) return null;

  return (
    <div className="modal-overlay">
      <div className="modal-content">
        <h2>Confirm Delete</h2>
        <p>Are you sure you want to delete <strong>{product.productName}</strong>?</p>
        
        <div className="modal-actions">
          <button className="btn-secondary" onClick={onClose}>No</button>
          <button className="btn-danger" onClick={() => onConfirm(product.productId)}>Yes</button>
        </div>
      </div>
    </div>
  );
}