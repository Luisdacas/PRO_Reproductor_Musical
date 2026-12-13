# Enunciado oficial del proyecto — Reproductor musical

> Copia textual de los lineamientos entregados por el docente. Es la **fuente de verdad**: si el plan o cualquier
> otro documento contradice esto, manda este archivo.

## 1. Enunciado

Desarrollar una aplicación multimedia que permita reproducir archivos musicales y transformar las señales digitales de
audio en representaciones gráficas y efectos visuales dinámicos en tiempo real.

El sistema deberá analizar características del audio, como la amplitud, frecuencia e intensidad, y utilizarlas para
modificar las propiedades de diferentes elementos geométricos, generando animaciones sincronizadas con la música.

Los estudiantes deberán implementar los algoritmos de computación gráfica estudiados durante la asignatura, aplicando
técnicas de discretización, relleno, generación de curvas, recorte y transformaciones geométricas.

## 2. Objetivo

Desarrollar un reproductor musical interactivo que integre el procesamiento de señales de audio con algoritmos de
computación gráfica para generar representaciones visuales dinámicas en 2D y 3D.

## 3. Requerimientos funcionales

| Módulo | Funcionalidades mínimas |
|---|---|
| Reproductor musical | Cargar archivos MP3 o WAV, reproducir, pausar, detener y controlar el volumen. |
| Procesamiento de audio | Obtener la amplitud y los componentes de frecuencia de la señal de audio. |
| Forma de onda | Representar gráficamente la amplitud de la señal en función del tiempo. |
| Espectro de frecuencias | Generar barras dinámicas que representen las diferentes bandas de frecuencia. |
| Efectos geométricos | Generar círculos, elipses, líneas y polígonos sincronizados con el audio. |
| Curvas paramétricas | Generar efectos visuales mediante curvas Bézier y B-Spline. |
| Transformaciones | Modificar el tamaño, posición, orientación y color de las figuras según las características del audio. |
| Recorte | Controlar los límites del área de visualización gráfica. |
| Perspectiva | Implementar al menos un efecto visual tridimensional mediante modelos Wireframe. |
| Personalización | Permitir seleccionar diferentes efectos visuales y configuraciones de color. |

## 4. Algoritmos y técnicas obligatorias

- DDA y Bresenham.
- Punto medio para círculos y elipses.
- Relleno de figuras (Flood Fill).
- Cohen-Sutherland y Sutherland-Hodgman.
- Curvas Bézier y B-Spline.
- Transformaciones geométricas en 2D y 3D.
- Proyección en perspectiva.
- Transformada rápida de Fourier (FFT) para el análisis de frecuencias del audio.

## 5. Restricciones técnicas

Se deberá aplicar C# con programación orientada a objetos e implementar los algoritmos gráficos mediante código propio.
No se permitirá utilizar motores gráficos ni visualizadores musicales preconstruidos.

Se permitirá utilizar bibliotecas externas para la reproducción, decodificación y procesamiento del audio, como NAudio,
incluyendo la implementación de la FFT.

## 6. Entregables

Código fuente, repositorio GitHub, informe y sustentación práctica.
