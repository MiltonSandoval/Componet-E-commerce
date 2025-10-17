import styles from './SearchBar.module.css';
import { Search } from 'react-feather';

export const SearchBar = () => {
  return (
    <div className={styles.searchBar}>
      <input 
        type="text" 
        className={styles.searchInput} 
        placeholder="Buscar productos, categorías..." 
      />
      <Search size={20} className={styles.searchIcon} />
    </div>
  );
};
