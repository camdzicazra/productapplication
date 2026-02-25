// src/App.jsx
import { useState, useEffect } from 'react';
import { getAllProducts, createProduct, updateProduct, deleteProduct } from './services/productService'; 
import ProductTable from './components/ProductTable';
import AddProductModal from './components/AddProductModal';
import EditProductModal from './components/EditProductModal';
import DeleteProductModal from './components/DeleteProductModal';
import Notification from './components/Notification';
import './App.css';

function App() {
  const [products, setProducts] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);
  const [searchTerm, setSearchTerm] = useState('');
  const [toast, setToast] = useState({ message: '', type: '' });

  // Modal States
  const [isAddModalOpen, setIsAddModalOpen] = useState(false);
  const [isEditModalOpen, setIsEditModalOpen] = useState(false);
  const [isDeleteModalOpen, setIsDeleteModalOpen] = useState(false);
  const [selectedProduct, setSelectedProduct] = useState(null); 

  const showNotification = (message, type) => {
    setToast({ message, type });
    setTimeout(() => {
      setToast({ message: '', type: '' });
    }, 3000);
  };

  useEffect(() => {
    const delayDebounceFn = setTimeout(async () => {
      
      const currentInput = searchTerm.trim();
      
      const queryToFetch = currentInput.length >= 2 ? currentInput : '';

      try {
        setIsLoading(true);
        const data = await getAllProducts(queryToFetch); 
        setProducts(data);
        setIsLoading(false);
        setError(null);
      } catch (err) {
        showNotification("Failed to connect to database.", "error");
        setIsLoading(false);
      }
    }, 300);

    return () => clearTimeout(delayDebounceFn);
  }, [searchTerm]);

  const openEditModal = (product) => {
    setSelectedProduct(product);
    setIsEditModalOpen(true);
  };

  const openDeleteModal = (product) => {
    setSelectedProduct(product);
    setIsDeleteModalOpen(true);
  };

  const handleCreateProduct = async (newData) => {
    try {
      const newProduct = await createProduct(newData);
      setProducts([...products, newProduct]); 
      setIsAddModalOpen(false);
      showNotification("Product added successfully!", "success");
    } catch (err) {
      showNotification("Failed to add product: " + err.message, "error");
    }
  };

  const handleUpdateProduct = async (id, updatedData) => {
    try {
      const savedProduct = await updateProduct(id, updatedData);
      setProducts(products.map(p => p.productId === id ? savedProduct : p));
      setIsEditModalOpen(false); 
      showNotification("Product updated successfully!", "success");
    } catch (err) {
      showNotification("Failed to update product.", "error");
    }
  };

  const handleDeleteProduct = async (id) => {
    try {
      await deleteProduct(id);
      setProducts(products.filter(p => p.productId !== id));
      setIsDeleteModalOpen(false); 
      showNotification("Product deleted.", "success");
    } catch (err) {
      showNotification("Failed to delete product.", "error");
    }
  };

  return (
    <div className="app-container">
      
      <Notification 
        message={toast.message} 
        type={toast.type} 
        onClose={() => setToast({ message: '', type: '' })} 
      />

      <div className="header-actions">
        <h1>Product Catalog</h1>
        
        <div className="header-controls">
          <input 
            type="text" 
            placeholder="Search by name or brand..." 
            className="search-input"
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
          <button className="btn-success" onClick={() => setIsAddModalOpen(true)}>
            + Add New Product
          </button>
        </div>
      </div>

      {isLoading && <p className="loading-message">Loading database...</p>}
      {error && <p className="error-message">Error connecting to server: {error}</p>}

      {!isLoading && !error && (
        <ProductTable 
          products={products} 
          onEditClick={openEditModal} 
          onDeleteClick={openDeleteModal} 
        />
      )}

      <AddProductModal 
        isOpen={isAddModalOpen} 
        onClose={() => setIsAddModalOpen(false)} 
        onSave={handleCreateProduct} 
        showNotification={showNotification}
      />

      <EditProductModal 
        isOpen={isEditModalOpen} 
        onClose={() => setIsEditModalOpen(false)} 
        onSave={handleUpdateProduct} 
        product={selectedProduct} 
        showNotification={showNotification}
      />

      <DeleteProductModal 
        isOpen={isDeleteModalOpen} 
        onClose={() => setIsDeleteModalOpen(false)} 
        onConfirm={handleDeleteProduct} 
        product={selectedProduct} 
      />
    </div>
  );
}

export default App;