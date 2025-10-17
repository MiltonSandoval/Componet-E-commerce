import styles from './ProductCard.module.css';
import { Star } from 'react-feather';
import type { Product } from '../../types/product';

// Define las props que nuestro componente recibirá
type ProductCardProps = {
  product: Product;
};

// Una función de ayuda para renderizar las estrellas de calificación
const renderStars = (rating: number) => {
  const stars = [];
  // Crea 5 estrellas, y las rellena según el rating
  for (let i = 1; i <= 5; i++) {
    stars.push(
      <Star 
        key={i} 
        size={16} 
        fill={i <= rating ? 'currentColor' : 'none'} 
      />
    );
  }
  return stars;
};

import { API_DOMAIN } from '../../api/endpoints';
import { useCart } from '../../context/CartContext';

export const ProductCard = ({ product }: ProductCardProps) => {
  const { addToCart, cartItems } = useCart();

  // Buscamos si este producto ya está en el carrito para saber su cantidad
  const itemInCart = cartItems.find(item => item.product.id === product.id);
  const quantityInCart = itemInCart ? itemInCart.quantity : 0;

  const handleAddToCart = () => {
    addToCart(product);
  };

  const fullImageUrl = `${API_DOMAIN}${product.imagenUrl}`;

  return (
    <div className={styles.productCard}>
      <img src={fullImageUrl} alt={product.nombre} className={styles.productImage} />
      <div className={styles.productInfo}>
        <h3 className={styles.productTitle}>{product.nombre}</h3>
        <div className={styles.productPrice}>${product.precio.toFixed(2)}</div>
        <p className={styles.productStock}>{product.cantidadStock} en stock</p>
        <div className={styles.productRating}>
          {renderStars(product.rating)}
          <span className={styles.ratingCount}>({product.reviewCount})</span>
        </div>
        <div className={styles.productFooter}>
          <button className={styles.addToCart} onClick={handleAddToCart}>
            Añadir al Carrito
          </button>
          <span className={`${styles.cartQuantity} ${quantityInCart > 0 ? styles.visible : ''}`}>
            {quantityInCart}
          </span>
        </div>
      </div>
    </div>
  );
};
