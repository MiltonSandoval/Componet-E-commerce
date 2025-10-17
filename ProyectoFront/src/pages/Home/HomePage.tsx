import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { ComponentCard } from '../../components/shared/ComponentCard';
import { SearchBar } from '../../components/search/SearchBar';
import { HorizontalScroller } from '../../components/shared/HorizontalScroller';
import { ProductCard } from '../../components/products/ProductCard';
import { CategoryCard } from '../../components/categories/CategoryCard';
import { BusinessCard } from '../../components/businesses/BusinessCard';
import { getAllProducts } from '../../api/productService';
import { getAllCategories } from '../../api/categoryService';
import { getAllBusinesses } from '../../api/businessService';
import type { Product } from '../../types/product';
import type { Category } from '../../types/category';
import type { Business } from '../../types/negocio';
import styles from './Home.module.css';

export const HomePage = () => {
    const [products, setProducts] = useState<Product[]>([]);
    const [categories, setCategories] = useState<Category[]>([]);
    const [businesses, setBusinesses] = useState<Business[]>([]);

    useEffect(() => {
        const fetchAllData = async () => {
            try {
                const [productsData, categoriesData, businessesData] = await Promise.all([
                    getAllProducts(),
                    getAllCategories(),
                    getAllBusinesses(),
                ]);
                setProducts(productsData);
                setCategories(categoriesData);
                setBusinesses(businessesData);
            } catch (error) {
                console.error("Error al cargar los datos de la página principal:", error);
                // Aquí se podría manejar el estado de error en la UI
            }
        };

        fetchAllData();
    }, []);

    const renderSectionHeader = (title: string) => (
        <div className={styles.sectionHeader}>
            <h2>{title}</h2>
        </div>
    );

    return (
        <div className={styles.homePage}>
            <ComponentCard title="Buscar Productos">
                <SearchBar />
            </ComponentCard>

            <ComponentCard>
                {renderSectionHeader("Productos Destacados")}
                <HorizontalScroller>
                    {products.slice(0, 6).map(product => (
                        <ProductCard key={product.id} product={product} />
                    ))}
                </HorizontalScroller>
            </ComponentCard>

            <ComponentCard>
                {renderSectionHeader("Categorías Populares")}
                <HorizontalScroller>
                    {categories.slice(0, 6).map(category => (
                        <CategoryCard key={category.id} category={category} />
                    ))}
                </HorizontalScroller>
            </ComponentCard>

            <ComponentCard>
                {renderSectionHeader("Negocios Populares")}
                <HorizontalScroller>
                    {businesses.slice(0, 6).map(business => (
                        <BusinessCard key={business.id} business={business} />
                    ))}
                </HorizontalScroller>
            </ComponentCard>
        </div>
    );
};
