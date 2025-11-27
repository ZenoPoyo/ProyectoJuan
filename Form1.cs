using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Drawing;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Dictionary<string, Producto> _catalogo = new Dictionary<string, Producto>();
        private decimal _total = 0m;
        private PrintDocument printDoc = new PrintDocument();

        public Form1()
        {
            InitializeComponent();
            InicializarCatalogo();
            ConfigurarGrid();

            printDoc.PrintPage += printDoc_PrintPage;
            txtCodigoBarras.KeyDown += txtCodigoBarras_KeyDown;
            btnImprimir.Click += btnImprimir_Click;
            //btnEliminar.Click += btnEliminar_Click;

            AplicarEstilos();   // 👉 aquí

            txtCodigoBarras.Focus();
        }

        private void InicializarCatalogo()
        {
            // Aquí inventas tus códigos y productos
            _catalogo["750100000001"] = new Producto { Codigo = "750100000001", Nombre = "Coca Cola 600ml", Precio = 15.50m };
            _catalogo["750100000002"] = new Producto { Codigo = "750100000002", Nombre = "Sabritas 45g", Precio = 12.00m };
            _catalogo["750100000003"] = new Producto { Codigo = "750100000003", Nombre = "Galletas Oreo", Precio = 18.75m };
            _catalogo["073390055172"] = new Producto { Codigo = "073390055172", Nombre = "Chicles", Precio = 5.75m };
            _catalogo["750100000004"] = new Producto { Codigo = "750100000004", Nombre = "Pepsi 600ml", Precio = 15.00m };
            _catalogo["750100000005"] = new Producto { Codigo = "750100000005", Nombre = "Agua Ciel 1L", Precio = 10.00m };
            _catalogo["750100000006"] = new Producto { Codigo = "750100000006", Nombre = "Pan Bimbo Grande", Precio = 38.50m };
            _catalogo["750100000007"] = new Producto { Codigo = "750100000007", Nombre = "Huevos 12 pzas", Precio = 32.00m };
            _catalogo["750100000008"] = new Producto { Codigo = "750100000008", Nombre = "Leche Lala 1L", Precio = 22.50m };
            _catalogo["750100000009"] = new Producto { Codigo = "750100000009", Nombre = "Galletas Marías", Precio = 14.00m };
            _catalogo["750100000010"] = new Producto { Codigo = "750100000010", Nombre = "Atún Dolores 140g", Precio = 18.20m };
            _catalogo["750100000011"] = new Producto { Codigo = "750100000011", Nombre = "Arroz Verde Valle 1kg", Precio = 25.90m };
            _catalogo["750100000012"] = new Producto { Codigo = "750100000012", Nombre = "Frijol Negro 900g", Precio = 28.00m };
            _catalogo["750100000013"] = new Producto { Codigo = "750100000013", Nombre = "Aceite 1L", Precio = 39.50m };
            _catalogo["750100000014"] = new Producto { Codigo = "750100000014", Nombre = "Azúcar 1kg", Precio = 20.00m };
            _catalogo["750100000015"] = new Producto { Codigo = "750100000015", Nombre = "Sal 1kg", Precio = 12.00m };
            _catalogo["750100000016"] = new Producto { Codigo = "750100000016", Nombre = "Café Soluble 100g", Precio = 48.00m };
            _catalogo["750100000017"] = new Producto { Codigo = "750100000017", Nombre = "Té Negro 25 sobres", Precio = 22.00m };
            _catalogo["750100000018"] = new Producto { Codigo = "750100000018", Nombre = "Queso Amarillo 200g", Precio = 33.00m };
            _catalogo["750100000019"] = new Producto { Codigo = "750100000019", Nombre = "Jamón de Pavo 250g", Precio = 42.00m };
            _catalogo["750100000020"] = new Producto { Codigo = "750100000020", Nombre = "Yogurt Fresa 1L", Precio = 28.50m };
            _catalogo["750100000021"] = new Producto { Codigo = "750100000021", Nombre = "Harina Hot Cakes 500g", Precio = 24.00m };
            _catalogo["750100000022"] = new Producto { Codigo = "750100000022", Nombre = "Cereal Corn Flakes 500g", Precio = 36.90m };
            _catalogo["750100000023"] = new Producto { Codigo = "750100000023", Nombre = "Sopa Instantánea", Precio = 13.50m };

        }

        private void ConfigurarGrid()
        {
            dgvCarrito.Columns.Clear();
            dgvCarrito.AllowUserToAddRows = false;

            dgvCarrito.Columns.Add("Codigo", "Código");
            dgvCarrito.Columns.Add("Nombre", "Producto");
            dgvCarrito.Columns.Add("Precio", "Precio");
            dgvCarrito.Columns.Add("Cantidad", "Cantidad");
            dgvCarrito.Columns.Add("Subtotal", "Subtotal");

            // Que solo se pueda editar la columna Cantidad
            dgvCarrito.Columns["Codigo"].ReadOnly = true;
            dgvCarrito.Columns["Nombre"].ReadOnly = true;
            dgvCarrito.Columns["Precio"].ReadOnly = true;
            dgvCarrito.Columns["Subtotal"].ReadOnly = true;
            dgvCarrito.Columns["Cantidad"].ReadOnly = false;

            // Para manejar cambios de cantidad
            dgvCarrito.CellEndEdit += dgvCarrito_CellEndEdit;
            dgvCarrito.KeyDown += dgvCarrito_KeyDown;
        }

        private void RecalcularTotal()
        {
            decimal total = 0m;

            foreach (DataGridViewRow row in dgvCarrito.Rows)
            {
                if (row.IsNewRow) continue;

                if (decimal.TryParse(row.Cells["Subtotal"].Value?.ToString(), out decimal sub))
                {
                    total += sub;
                }
            }

            _total = total;
            lblTotal.Text = $"Total: $ {_total:0.00}";
        }

        private void AplicarEstilos()
        {
            // Fondo general
            this.BackColor = Color.FromArgb(245, 245, 245);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // Label de instrucciones
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Botón Imprimir
            btnImprimir.FlatStyle = FlatStyle.Flat;
            btnImprimir.FlatAppearance.BorderSize = 0;
            btnImprimir.BackColor = Color.FromArgb(76, 175, 80);      // verde suave
            btnImprimir.ForeColor = Color.White;
            btnImprimir.Cursor = Cursors.Hand;

            // Botón Eliminar
            btnEliminar.BackColor = Color.FromArgb(244, 67, 54);       // rojo suave
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Cursor = Cursors.Hand;

            // DataGridView
            dgvCarrito.BackgroundColor = Color.White;
            dgvCarrito.BorderStyle = BorderStyle.None;
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrito.RowHeadersVisible = false;

            dgvCarrito.EnableHeadersVisualStyles = false;
            dgvCarrito.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvCarrito.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCarrito.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvCarrito.DefaultCellStyle.SelectionBackColor = Color.FromArgb(227, 242, 253);
            dgvCarrito.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvCarrito.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
        }

        private void txtCodigoBarras_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string codigo = txtCodigoBarras.Text.Trim();
                if (!string.IsNullOrEmpty(codigo))
                {
                    AgregarProductoPorCodigo(codigo);
                    txtCodigoBarras.Clear();
                }

                e.SuppressKeyPress = true; // quita el "ding"
            }
        }

        private void AgregarProductoPorCodigo(string codigo)
        {
            if (_catalogo.TryGetValue(codigo, out Producto prod))
            {
                // 1. ¿Ya existe este producto en el carrito?
                foreach (DataGridViewRow row in dgvCarrito.Rows)
                {
                    if (row.IsNewRow) continue;

                    if (row.Cells["Codigo"].Value?.ToString() == prod.Codigo)
                    {
                        // Aumentar cantidad en la misma fila
                        int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                        cantidad++;
                        row.Cells["Cantidad"].Value = cantidad;

                        decimal subtotal = cantidad * prod.Precio;
                        row.Cells["Subtotal"].Value = subtotal.ToString("0.00");

                        RecalcularTotal();
                        return;
                    }
                }



                // 2. Si no existe, agregar nueva fila con cantidad 1
                int cantidadInicial = 1;
                decimal subtotalInicial = prod.Precio * cantidadInicial;

                dgvCarrito.Rows.Add(
                    prod.Codigo,
                    prod.Nombre,
                    prod.Precio.ToString("0.00"),
                    cantidadInicial,
                    subtotalInicial.ToString("0.00")
                );

                RecalcularTotal();
            }
            else
            {
                MessageBox.Show("Producto no encontrado para el código: " + codigo,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                // CAMBIA este nombre por el de tu impresora térmica en Windows
                printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";

                if (!printDoc.PrinterSettings.IsValid)
                {
                    MessageBox.Show("La impresora configurada no es válida.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                printDoc.Print();

                // Opcional: limpiar venta
                dgvCarrito.Rows.Clear();
                _total = 0m;
                lblTotal.Text = "Total: $ 0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir: " + ex.Message);
            }
        }

        private void printDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Medidas básicas
            float y = 10;
            int leftMargin = 5;
            int pageWidth = e.PageBounds.Width;

            // Formatos de alineación
            StringFormat formatoCentro = new StringFormat() { Alignment = StringAlignment.Center };
            StringFormat formatoDerecha = new StringFormat() { Alignment = StringAlignment.Far };

            // Fuentes
            Font fontTitulo = new Font("Consolas", 11, FontStyle.Bold);
            Font fontNegrita = new Font("Consolas", 9, FontStyle.Bold);
            Font fontNormal = new Font("Consolas", 8, FontStyle.Regular);
            Font fontChico = new Font("Consolas", 7, FontStyle.Regular);

            // ===== ENCABEZADO =====
            e.Graphics.DrawString("TIENDA DEMO", fontTitulo, Brushes.Black,
                pageWidth / 2, y, formatoCentro);
            y += 18;

            e.Graphics.DrawString("RFC: XAXX010101000", fontChico, Brushes.Black, leftMargin, y);
            y += 13;
            e.Graphics.DrawString("Calle Falsa 123", fontChico, Brushes.Black, leftMargin, y);
            y += 13;
            e.Graphics.DrawString(DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                fontChico, Brushes.Black, leftMargin, y);
            y += 18;

            // Línea separadora
            e.Graphics.DrawLine(Pens.Black, leftMargin, y, pageWidth - leftMargin, y);
            y += 8;

            // ===== TITULO PRODUCTOS =====
            e.Graphics.DrawString("PRODUCTOS", fontNegrita, Brushes.Black,
                pageWidth / 2, y, formatoCentro);
            y += 15;

            e.Graphics.DrawLine(Pens.Black, leftMargin, y, pageWidth - leftMargin, y);
            y += 10;

            // Encabezado de columnas
            float xCant = leftMargin;
            float xDesc = leftMargin + 30;
            float xImporte = pageWidth - 10;

            e.Graphics.DrawString("Cant", fontChico, Brushes.Black, xCant, y);
            e.Graphics.DrawString("Descripción", fontChico, Brushes.Black, xDesc, y);
            e.Graphics.DrawString("Importe", fontChico, Brushes.Black, xImporte, y, formatoDerecha);
            y += 13;

            e.Graphics.DrawLine(Pens.Black, leftMargin, y, pageWidth - leftMargin, y);
            y += 8;

            // ===== LISTA DE PRODUCTOS =====
            foreach (DataGridViewRow row in dgvCarrito.Rows)
            {
                if (row.IsNewRow) continue;

                string nombre = row.Cells["Nombre"].Value.ToString();
                decimal precio = Convert.ToDecimal(row.Cells["Precio"].Value);
                int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                decimal subtotal = Convert.ToDecimal(row.Cells["Subtotal"].Value);

                // Descripción (primera línea)
                e.Graphics.DrawString($"{cantidad}", fontNormal, Brushes.Black, xCant, y);
                e.Graphics.DrawString(nombre, fontNormal, Brushes.Black, xDesc, y);
                e.Graphics.DrawString(subtotal.ToString("0.00"), fontNormal, Brushes.Black,
                    xImporte, y, formatoDerecha);
                y += 14;

                // Segunda línea pequeña: "x precio = subtotal"
                string lineaDet = $"{cantidad} x {precio:0.00} = {subtotal:0.00}";
                e.Graphics.DrawString(lineaDet, fontChico, Brushes.Black, xDesc, y);
                y += 14;
            }

            // ===== TOTAL =====
            y += 5;
            e.Graphics.DrawLine(Pens.Black, leftMargin, y, pageWidth - leftMargin, y);
            y += 12;

            e.Graphics.DrawString("TOTAL:", fontNegrita, Brushes.Black, xDesc, y);
            e.Graphics.DrawString(_total.ToString("0.00"), fontNegrita, Brushes.Black,
                xImporte, y, formatoDerecha);
            y += 20;

            // (Opcional) Campos de pago
            e.Graphics.DrawString("EFECTIVO: ____________", fontChico, Brushes.Black, leftMargin, y);
            y += 12;
            e.Graphics.DrawString("CAMBIO:   ____________", fontChico, Brushes.Black, leftMargin, y);
            y += 18;

            // ===== MENSAJE FINAL =====
            e.Graphics.DrawLine(Pens.Black, leftMargin, y, pageWidth - leftMargin, y);
            y += 15;

            e.Graphics.DrawString("¡GRACIAS POR SU COMPRA!", fontNormal, Brushes.Black,
                pageWidth / 2, y, formatoCentro);

            e.HasMorePages = false;
        }

        // Evento vacío para el label (para que el diseñador no se queje)
        private void label1_Click(object sender, EventArgs e)
        {
            // No hace nada
        }

        // Evento vacío para el Load del formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            // No hace nada por ahora
        }

        private void dgvCarrito_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvCarrito.Rows[e.RowIndex];

            // Solo nos interesa cuando editan la columna Cantidad
            if (dgvCarrito.Columns[e.ColumnIndex].Name == "Cantidad")
            {
                if (row.IsNewRow) return;

                // Validar cantidad
                if (!int.TryParse(row.Cells["Cantidad"].Value?.ToString(), out int cantidad) || cantidad < 1)
                {
                    cantidad = 1;
                    row.Cells["Cantidad"].Value = cantidad;
                }

                decimal precio = Convert.ToDecimal(row.Cells["Precio"].Value);
                decimal subtotal = cantidad * precio;
                row.Cells["Subtotal"].Value = subtotal.ToString("0.00");

                RecalcularTotal();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // 1. Si hay filas seleccionadas completas, usamos eso
            if (dgvCarrito.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvCarrito.SelectedRows)
                {
                    if (!row.IsNewRow)
                        dgvCarrito.Rows.Remove(row);
                }

                RecalcularTotal();
                return;
            }

            // 2. Si no hay filas seleccionadas, usamos la fila actual (la de la celda activa)
            if (dgvCarrito.CurrentRow != null && !dgvCarrito.CurrentRow.IsNewRow)
            {
                dgvCarrito.Rows.Remove(dgvCarrito.CurrentRow);
                RecalcularTotal();
                return;
            }

            // 3. Si de plano no hay nada seleccionado
            MessageBox.Show("Selecciona un producto para eliminar.", "Aviso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvCarrito_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnEliminar_Click(sender, e); // Reutilizamos el mismo botón
            }
        }

        private void btnImprimir_Click_1(object sender, EventArgs e)
        {

        }
    }

    public class Producto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    }
}
