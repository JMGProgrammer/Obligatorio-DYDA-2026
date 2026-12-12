import React, { useEffect, useState } from 'react';
import {
  View,
  Text,
  Image,
  ActivityIndicator,
  StyleSheet,
  TouchableOpacity,
} from 'react-native';
import { useRoute, useNavigation } from '@react-navigation/native';
import { articuloService } from '../services/articuloService';
import { ArticuloReadDTO, RootStackParamList } from '../types';
import type { RouteProp } from '@react-navigation/native';

type ArticuloDetalleRouteProp = RouteProp<RootStackParamList, 'ArticuloDetalle'>;

export default function ArticuloDetalleScreen() {
  const route = useRoute<ArticuloDetalleRouteProp>();
  const navigation = useNavigation<any>();
  const { slug } = route.params;

  const [articulo, setArticulo] = useState<ArticuloReadDTO | null>(null);
  const [cargando, setCargando] = useState(true);

  useEffect(() => {
    const cargar = async () => {
      try {
        const data = await articuloService.obtenerPorSlug(slug);
        setArticulo(data);
      } catch {
        navigation.navigate('Error', { titulo: 'Artículo no disponible', mensaje: 'No se pudo cargar el artículo. Volvé a intentarlo.' });
      } finally {
        setCargando(false);
      }
    };
    cargar();
  }, [slug, navigation]);

  if (cargando) {
    return (
      <View style={styles.contenedorCarga}>
        <ActivityIndicator size="large" color="#2563eb" />
      </View>
    );
  }

  if (!articulo) {
    return (
      <View style={styles.contenedorCarga}>
        <TouchableOpacity onPress={() => navigation.goBack()}>
          <Text style={styles.errorTexto}>No se pudo cargar. Volver</Text>
        </TouchableOpacity>
      </View>
    );
  }

  return (
    <View style={styles.container}>
      {articulo.portadaUrl ? (
        <Image
          source={{ uri: articulo.portadaUrl }}
          style={styles.imagen}
          resizeMode="cover"
        />
      ) : (
        <View style={styles.placeholderImagen}>
          <Text style={styles.placeholderTexto}>Sin imagen</Text>
        </View>
      )}
      <View style={styles.contenido}>
        <Text style={styles.titulo}>{articulo.titulo}</Text>
        <Text style={styles.fecha}>
          {articulo.fechaPublicacion
            ? new Date(articulo.fechaPublicacion).toLocaleDateString('es-ES')
            : ''}
        </Text>
        <Text style={styles.autor}>Por {articulo.autorNombre}</Text>
        <Text style={styles.contenidoTexto}>{articulo.contenido}</Text>
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#fff',
  },
  imagen: {
    width: '100%',
    height: 240,
  },
  placeholderImagen: {
    width: '100%',
    height: 240,
    backgroundColor: '#e2e8f0',
    alignItems: 'center',
    justifyContent: 'center',
  },
  placeholderTexto: {
    color: '#94a3b8',
    fontSize: 14,
  },
  contenido: {
    padding: 16,
  },
  titulo: {
    fontSize: 24,
    fontWeight: '800',
    color: '#0f172a',
    marginBottom: 12,
  },
  fecha: {
    fontSize: 14,
    color: '#64748b',
    marginBottom: 16,
  },
  autor: {
    fontSize: 14,
    fontWeight: '600',
    color: '#2563eb',
    marginBottom: 16,
  },
  contenidoTexto: {
    fontSize: 16,
    color: '#334155',
    lineHeight: 24,
  },
  contenedorCarga: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
  },
  errorTexto: {
    color: '#ef4444',
    fontSize: 16,
  },
});
