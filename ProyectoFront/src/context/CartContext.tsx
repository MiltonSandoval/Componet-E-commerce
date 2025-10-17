import { createContext, useState, useContext, ReactNode, useMemo } from 'react';
import type { Product } from '../types/product'; // Importamos el tipo Product

// Define la "forma" de un item en el carrito
export type CartItem = {
  product: Product;
  quantity: number;
};

// Define la "forma" de todo lo que nuestro contexto proveerá
type CartContextType = {
  cartItems: CartItem[];
  isCartOpen: boolean;
  itemCount: number;
  cartTotal: number;
  addToCart: (product: Product) => void;
  increaseQuantity: (productId: string) => void;
  decreaseQuantity: (productId: string) => void;
  removeFromCart: (productId: string) => void;
  openCart: () => void;
  closeCart: () => void;
};

// Creamos el Contexto
const CartContext = createContext<CartContextType | undefined>(undefined);

// Creamos el componente Proveedor
type CartProviderProps = {
  children: ReactNode;
};

export const CartProvider = ({ children }: CartProviderProps) => {
  const [cartItems, setCartItems] = useState<CartItem[]>([]);
  const [isCartOpen, setIsCartOpen] = useState(false);

  const openCart = () => setIsCartOpen(true);
  const closeCart = () => setIsCartOpen(false);

  const addToCart = (product: Product) => {
    setCartItems(prevItems => {
      const existingItem = prevItems.find(item => item.product.id === product.id);
      if (existingItem) {
        // Si el item ya existe, incrementamos su cantidad
        return prevItems.map(item =>
          item.product.id === product.id
            ? { ...item, quantity: item.quantity + 1 }
            : item
        );
      }
      // Si es un item nuevo, lo añadimos al carrito
      return [...prevItems, { product, quantity: 1 }];
    });
    openCart(); // Abrimos el panel del carrito al añadir un producto
  };

  const increaseQuantity = (productId: string) => {
    setCartItems(prevItems =>
      prevItems.map(item =>
        item.product.id === productId
          ? { ...item, quantity: item.quantity + 1 }
          : item
      )
    );
  };

  const decreaseQuantity = (productId: string) => {
    setCartItems(prevItems => {
      const existingItem = prevItems.find(item => item.product.id === productId);
      // Si la cantidad es 1, al disminuir se elimina el producto del carrito
      if (existingItem && existingItem.quantity === 1) {
        return prevItems.filter(item => item.product.id !== productId);
      }
      // Si es mayor a 1, solo disminuimos la cantidad
      return prevItems.map(item =>
        item.product.id === productId
          ? { ...item, quantity: item.quantity - 1 }
          : item
      );
    });
  };

  const removeFromCart = (productId: string) => {
    setCartItems(prevItems => prevItems.filter(item => item.product.id !== productId));
  };

  // Calculamos el número total de items y el precio total.
  // `useMemo` es una optimización: estos valores solo se recalcularán si `cartItems` cambia.
  const itemCount = useMemo(() => {
    return cartItems.reduce((total, item) => total + item.quantity, 0);
  }, [cartItems]);

  const cartTotal = useMemo(() => {
    return cartItems.reduce((total, item) => total + item.product.price * item.quantity, 0);
  }, [cartItems]);

  // El valor que será accesible por todos los componentes hijos
  const value = {
    cartItems,
    isCartOpen,
    itemCount,
    cartTotal,
    addToCart,
    increaseQuantity,
    decreaseQuantity,
    removeFromCart,
    openCart,
    closeCart,
  };

  return (
    <CartContext.Provider value={value}>
      {children}
    </CartContext.Provider>
  );
};

// Hook personalizado para un acceso fácil y seguro al contexto
export const useCart = () => {
  const context = useContext(CartContext);
  if (context === undefined) {
    throw new Error('useCart debe ser usado dentro de un CartProvider');
  }
  return context;
};
