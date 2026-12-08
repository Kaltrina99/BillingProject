import React, { useState, useEffect } from 'react';
import axios from 'axios';
import ProductForm from './ProductForm';
export { Product };
const Product = () => {
  const [products, setProducts] = useState([]);
  const [showForm, setShowForm] = useState(false);
  const [error, setError] = useState('');
  useEffect(() => {
    fetchProducts();
  }, []);

  const fetchProducts = async () => {
    try {
      const response = await axios.get(`${process.env.REACT_APP_API_URL}/api/Product`);
      setProducts(response.data);
      setError('');
    } catch (error) {
      console.error('Error fetching products:', error);
      setError('Unable to load products. Please try again.');
    }
  };

  const handleProductCreated = () => {
    setShowForm(false);
    fetchProducts();
  };

  return (
    <div>
      <h2>Product List</h2>
      <button onClick={() => setShowForm(!showForm)}>Create New Product</button>
      {showForm && <ProductForm onProductCreated={handleProductCreated} />}
      {error && <p role="alert">{error}</p>}
      <ul>
        {products.map((product) => (
          <li key={product.productId}>{product.productName} - ${product.price}</li>
        ))}
      </ul>
    </div>
  );
};
