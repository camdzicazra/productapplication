// src/components/AddProductModal.jsx
import { useState } from 'react';
import './Modal.css';

export default function AddProductModal({ isOpen, onClose, onSave, showNotification }) {
  const [formData, setFormData] = useState({ productName: '', brand: '', price: 0, description: '', stock: 0 });
  const [errors, setErrors] = useState({});

  if (!isOpen) return null;

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData({
      ...formData,
      [name]: name === 'price' ? parseFloat(value) || 0 : 
              name === 'stock' ? parseInt(value, 10) || 0 : value
    });
    
    if (errors[name]) {
      setErrors({ ...errors, [name]: null });
    }
  };

  const validateForm = () => {
    const newErrors = {};
    if (!formData.productName.trim()) newErrors.productName = true;
    if (!formData.brand.trim()) newErrors.brand = true;
    if (formData.price <= 0) newErrors.price = true;
    if (formData.stock < 0) newErrors.stock = true;

    setErrors(newErrors);
    
    if (Object.keys(newErrors).length > 0) {
      if (showNotification) {
        showNotification("Please fill in all the required fields", "warning");
      }
      return false; 
    }
    
    return true; 
  };

  const handleSaveClick = () => {
    if (validateForm()) {
      onSave(formData);
      setFormData({ productName: '', brand: '', price: 0, description: '', stock: 0 }); 
      setErrors({});
    }
  };

  const handleClose = () => {
    setErrors({});
    onClose();
  };

  return (
    <div className="modal-overlay">
      <div className="modal-content">
        <button className="close-x-btn" onClick={handleClose}>×</button>
        <h2>Add New Product</h2>

        <div className="form-group">
          <label>Product Name {errors.productName && <span className="error-asterisk">*</span>}</label>
          <input type="text" name="productName" className={`modal-input ${errors.productName ? 'error' : ''}`} value={formData.productName} onChange={handleChange} />
        </div>

        <div className="form-group">
          <label>Brand {errors.brand && <span className="error-asterisk">*</span>}</label>
          <input type="text" name="brand" className={`modal-input ${errors.brand ? 'error' : ''}`} value={formData.brand} onChange={handleChange} />
        </div>

        <div className="form-group">
          <label>Price {errors.price && <span className="error-asterisk">*</span>}</label>
          <input type="text" name="price" className={`modal-input ${errors.price ? 'error' : ''}`} value={formData.price} onChange={handleChange} />
        </div>

        <div className="form-group">
          <label>Description</label>
          <input type="text" name="description" className="modal-input" value={formData.description} onChange={handleChange} />
        </div>

        <div className="form-group">
          <label>Stock {errors.stock && <span className="error-asterisk">*</span>}</label>
          <input type="text" name="stock" className={`modal-input ${errors.stock ? 'error' : ''}`} value={formData.stock} onChange={handleChange} />
        </div>

        <div className="modal-actions">
          <button className="btn-primary" onClick={handleSaveClick}>+ Add Product</button>
        </div>
      </div>
    </div>
  );
}
