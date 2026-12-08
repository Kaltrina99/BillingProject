import React, { useState } from 'react';
import { fetchWrapper } from '_helpers';

const ProductForm = ({ onProductCreated }) => {
  const [product, setProduct] = useState({
    productName: '',
    price: 0,
  });
  const [error, setError] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setProduct((prevProduct) => ({
      ...prevProduct,
      [name]: value,
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setIsSubmitting(true);
    try {
      const createdProduct = await fetchWrapper.post(
        `${process.env.REACT_APP_API_URL}/api/Product`,
        { ...product, price: Number(product.price) }
      );
      onProductCreated(createdProduct);
      setProduct({
        productName: '',
        price: 0,
      });
    } catch (error) {
      setError(typeof error === 'string' ? error : 'Unable to create product. Please try again.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <div>
      <h2>Create New Product</h2>
      <form onSubmit={handleSubmit}>
        <div>
          <label htmlFor="productName">Product Name:</label>
          <input
            id="productName"
            type="text"
            name="productName"
            value={product.productName}
            onChange={handleChange}
            required
          />
        </div>
        <div>
          <label htmlFor="price">Price:</label>
          <input
            id="price"
            type="number"
            name="price"
            min="0"
            step="0.01"
            value={product.price}
            onChange={handleChange}
            required
          />
        </div>
        <button type="submit" disabled={isSubmitting}>
          {isSubmitting ? 'Creating…' : 'Create'}
        </button>
        {error && <p role="alert">{error}</p>}
      </form>
    </div>
  );
};

export default ProductForm;
