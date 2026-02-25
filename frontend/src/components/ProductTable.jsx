// src/components/ProductTable.jsx
import './ProductTable.css';

export default function ProductTable({ products, onEditClick, onDeleteClick }) {
  if (!products || products.length === 0) return <p>No products available.</p>;

  return (
    <div className="table-container">
      <div className="table-header">
        <div>ID</div>
        <div>Product Name</div>
        <div>Brand</div>
        <div>Price</div>
        <div>Description</div> 
        <div>Stock</div>
        <div>Actions</div>
      </div>

      {products.map((product) => (
        <div key={product.productId} className="table-row">
          <div>{product.productId}</div>
          <div>{product.productName}</div>
          <div>{product.brand}</div>
          <div>{product.price.toFixed(2)} €</div>
          <div>{product.description}</div>
          <div>{product.stock}</div>
          <div>
            <button onClick={() => onEditClick(product)} className="action-btn" title="Edit">
              <img src="https://cdn-icons-png.flaticon.com/512/1159/1159633.png" alt="Edit" className="action-icon" />
            </button>
            <button onClick={() => onDeleteClick(product)} className="action-btn" title="Delete">
              <img src="https://cdn-icons-png.flaticon.com/512/1214/1214428.png" alt="Delete" className="action-icon" />
            </button>
          </div>
        </div>
      ))}
    </div>
  );
}