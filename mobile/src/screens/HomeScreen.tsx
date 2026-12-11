import React, { useEffect, useState } from 'react';
import {
  View,
  Text,
  FlatList,
  ActivityIndicator,
  RefreshControl,
  StyleSheet,
  TouchableOpacity,
  Platform,
} from 'react-native';
import { useAuth } from '../context/AuthContext';
import { articuloService } from '../services/articuloService';
import { ArticuloCard } from '../components/ArticuloCard';
import { ArticuloReadDTO } from '../types';

export default function HomeScreen({ navigation }: any) {
  const [articulos, setArticulos] = useState<ArticuloReadDTO[]>([]);
  const [cargando, setCargando] = useState(true);
  const [refrescando, setRefrescando] = useState(false);
  const { state: authState, logout } = useAuth();

  const cargarArticulos = async () => {
    setCargando(true);
    try {
      const data = await articuloService.listarPublicados();
      setArticulos(data);
    } catch (error: any) {
      console.error('Error cargando artículos:', error);
    } finally {
      setCargando(false);
      setRefrescando(false);
    }
  };

  useEffect(() => {
    cargarArticulos();
  }, []);

  const renderItem = ({ item }: { item: ArticuloReadDTO }) => (
    <ArticuloCard
      articulo={item}
      onPress={() => navigation.navigate('ArticuloDetalle', { slug: item.slug })}
    />
  );

  if (cargando) {
    return (
      <View style={styles.contenedorCarga}>
        <ActivityIndicator size="large" color="#2563eb" />
      </View>
    );
  }

  return (
    <View style={styles.container}>
      <View style={styles.header}>
        <Text style={styles.titulo}>Reporteros</Text>
        <TouchableOpacity
          style={styles.botonSalir}
          onPress={async () => {
            await logout();
          }}
        >
          <Text style={styles.botonSalirTexto}>Salir</Text>
        </TouchableOpacity>
      </View>
      <Text style={styles.subtitulo}>
        {authState.usuario?.nombre ? `Hola, ${authState.usuario.nombre}` : ''}
      </Text>
      <FlatList
        data={articulos}
        renderItem={renderItem}
        keyExtractor={(item) => String(item.id)}
        contentContainerStyle={styles.lista}
        refreshControl={
          <RefreshControl refreshing={refrescando} onRefresh={cargarArticulos} />
        }
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#f8fafc',
    paddingTop: Platform.OS === 'android' ? 24 : 0,
  },
  header: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    paddingHorizontal: 16,
    marginBottom: 16,
  },
  titulo: {
    fontSize: 24,
    fontWeight: '800',
    color: '#0f172a',
  },
  subtitulo: {
    fontSize: 16,
    color: '#64748b',
    marginHorizontal: 16,
    marginBottom: 8,
  },
  botonSalir: {
    padding: 8,
  },
  botonSalirTexto: {
    fontSize: 14,
    color: '#ef4444',
    fontWeight: '600',
  },
  lista: {
    paddingHorizontal: 4,
    paddingBottom: 24,
  },
  contenedorCarga: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
  },
});
