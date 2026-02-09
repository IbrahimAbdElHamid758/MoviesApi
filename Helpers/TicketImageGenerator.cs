using MoviesApi.Models;
using QRCoder;
using SkiaSharp;

namespace MoviesApi.Helpers;

/// <summary>
/// Generates boarding-pass-style ticket images from TicketInfo data using SkiaSharp.
/// Renders a clean, professional ticket layout suitable for mobile display.
/// </summary>
public static class TicketImageGenerator
{
    // Ticket canvas dimensions (designed for mobile display)
    private const int TicketWidth = 900;
    private const int TicketHeight = 1300;
    private const int Padding = 40;
    private const int QrSize = 220;
    private const float CornerRadius = 24f;

    // Color palette
    private static readonly SKColor BackgroundColor = new(0xF5, 0xF5, 0xF5);
    private static readonly SKColor CardColor = SKColors.White;
    private static readonly SKColor PrimaryColor = new(0x1B, 0x5E, 0x20);     // Dark green
    private static readonly SKColor SecondaryColor = new(0x2E, 0x7D, 0x32);   // Medium green
    private static readonly SKColor AccentColor = new(0x43, 0xA0, 0x47);      // Light green
    private static readonly SKColor TextPrimary = new(0x21, 0x21, 0x21);
    private static readonly SKColor TextSecondary = new(0x75, 0x75, 0x75);
    private static readonly SKColor DividerColor = new(0xE0, 0xE0, 0xE0);
    private static readonly SKColor CancelledBg = new(0x77, 0x2D, 0x2D);
    private static readonly SKColor ActiveBg = new(0x2D, 0x77, 0x56);
    private static readonly SKColor PendingBg = new(0xE3, 0xDF, 0xA1);

    /// <summary>
    /// Renders a single TicketInfo object into a PNG image byte array.
    /// </summary>
    /// <param name="ticket">The ticket information to render.</param>
    /// <param name="lang">Language code for localization of labels.</param>
    /// <returns>A byte array containing the PNG image data.</returns>
    public static byte[] GenerateTicketImage(TicketInfo ticket, string lang = "ar")
    {
        using var surface = SKSurface.Create(new SKImageInfo(TicketWidth, TicketHeight));
        var canvas = surface.Canvas;

        // Background
        canvas.Clear(BackgroundColor);

        // Main card with rounded rectangle
        var cardRect = new SKRect(Padding, Padding, TicketWidth - Padding, TicketHeight - Padding);
        using var cardPaint = new SKPaint
        {
            Color = CardColor,
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };
        canvas.DrawRoundRect(cardRect, CornerRadius, CornerRadius, cardPaint);

        // Card shadow effect
        using var shadowPaint = new SKPaint
        {
            Color = new SKColor(0, 0, 0, 25),
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2
        };
        canvas.DrawRoundRect(cardRect, CornerRadius, CornerRadius, shadowPaint);

        float yOffset = Padding + 20;

        // === Header Banner ===
        yOffset = DrawHeaderBanner(canvas, ticket, lang, yOffset);

        // === Status Badge ===
        yOffset = DrawStatusBadge(canvas, ticket, lang, yOffset);

        // === Passenger Info Section ===
        yOffset = DrawPassengerInfo(canvas, ticket, lang, yOffset);

        // === Divider ===
        yOffset = DrawDashedDivider(canvas, yOffset);

        // === Trip Details Section ===
        yOffset = DrawTripDetails(canvas, ticket, lang, yOffset);

        // === Divider ===
        yOffset = DrawDashedDivider(canvas, yOffset);

        // === Station Info ===
        yOffset = DrawStationInfo(canvas, ticket, lang, yOffset);

        // === Divider ===
        yOffset = DrawDashedDivider(canvas, yOffset);

        // === Seat / Gate / Cart Info ===
        yOffset = DrawSeatInfo(canvas, ticket, lang, yOffset);

        // === Price Section ===
        yOffset = DrawPriceSection(canvas, ticket, lang, yOffset);

        // === QR Code Section ===
        DrawQrCodeSection(canvas, ticket, yOffset);

        // Render to PNG
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, 90);
        return data.ToArray();
    }

    private static float DrawHeaderBanner(SKCanvas canvas, TicketInfo ticket, string lang, float yOffset)
    {
        var bannerRect = new SKRect(Padding, yOffset, TicketWidth - Padding, yOffset + 80);
        using var bannerPaint = new SKPaint
        {
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        // Gradient banner
        bannerPaint.Shader = SKShader.CreateLinearGradient(
            new SKPoint(bannerRect.Left, bannerRect.Top),
            new SKPoint(bannerRect.Right, bannerRect.Bottom),
            new[] { PrimaryColor, SecondaryColor },
            null,
            SKShaderTileMode.Clamp);

        // Top rounded corners only - draw a path manually
        using var bannerPath = new SKPath();
        bannerPath.MoveTo(bannerRect.Left, bannerRect.Bottom);
        bannerPath.LineTo(bannerRect.Left, bannerRect.Top + CornerRadius);
        bannerPath.ArcTo(new SKRect(bannerRect.Left, bannerRect.Top,
            bannerRect.Left + 2 * CornerRadius, bannerRect.Top + 2 * CornerRadius),
            180, 90, false);
        bannerPath.LineTo(bannerRect.Right - CornerRadius, bannerRect.Top);
        bannerPath.ArcTo(new SKRect(bannerRect.Right - 2 * CornerRadius, bannerRect.Top,
            bannerRect.Right, bannerRect.Top + 2 * CornerRadius),
            270, 90, false);
        bannerPath.LineTo(bannerRect.Right, bannerRect.Bottom);
        bannerPath.Close();
        canvas.DrawPath(bannerPath, bannerPaint);

        // Header title
        var title = GetLabel("BoardingPass", lang);
        using var titlePaint = new SKPaint
        {
            Color = SKColors.White,
            IsAntialias = true,
            TextSize = 28,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold),
            TextAlign = SKTextAlign.Center
        };
        canvas.DrawText(title, TicketWidth / 2f, yOffset + 52, titlePaint);

        return yOffset + 90;
    }

    private static float DrawStatusBadge(SKCanvas canvas, TicketInfo ticket, string lang, float yOffset)
    {
        var statusColor = GetStatusColor(ticket.qrColor);
        var statusText = GetStatusText(ticket, lang);

        using var badgePaint = new SKPaint
        {
            Color = statusColor,
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };

        var textWidth = MeasureText(statusText, 18);
        var badgeWidth = textWidth + 40;
        var badgeX = (TicketWidth - badgeWidth) / 2f;
        var badgeRect = new SKRect(badgeX, yOffset, badgeX + badgeWidth, yOffset + 36);

        canvas.DrawRoundRect(badgeRect, 18, 18, badgePaint);

        using var textPaint = new SKPaint
        {
            Color = SKColors.White,
            IsAntialias = true,
            TextSize = 18,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold),
            TextAlign = SKTextAlign.Center
        };
        canvas.DrawText(statusText, TicketWidth / 2f, yOffset + 25, textPaint);

        return yOffset + 50;
    }

    private static float DrawPassengerInfo(SKCanvas canvas, TicketInfo ticket, string lang, float yOffset)
    {
        yOffset += 10;

        // Passenger name label
        DrawLabelValue(canvas, GetLabel("PassengerName", lang),
            ticket.PASSENGER_NAME ?? "-", Padding + 30, yOffset);

        yOffset += 55;

        // Passenger number and service name side by side
        DrawLabelValue(canvas, GetLabel("PassengerNo", lang),
            ticket.PASSENGER_NO ?? "-", Padding + 30, yOffset, (TicketWidth - 2 * Padding) / 2);

        DrawLabelValue(canvas, GetLabel("ServiceName", lang),
            ticket.SERVICE_NAME ?? "-", TicketWidth / 2f, yOffset, (TicketWidth - 2 * Padding) / 2);

        return yOffset + 60;
    }

    private static float DrawTripDetails(SKCanvas canvas, TicketInfo ticket, string lang, float yOffset)
    {
        yOffset += 10;
        var halfWidth = (TicketWidth - 2 * Padding) / 2;

        // Trip Date and Time
        DrawLabelValue(canvas, GetLabel("TripDate", lang),
            ticket.TRIP_DATE_G ?? "-", Padding + 30, yOffset, halfWidth);

        DrawLabelValue(canvas, GetLabel("TripTime", lang),
            ticket.TRIP_TIME ?? "-", TicketWidth / 2f, yOffset, halfWidth);

        yOffset += 55;

        // Trip Type and Reservation Date
        DrawLabelValue(canvas, GetLabel("TripType", lang),
            ticket.TRIP_TYPE ?? "-", Padding + 30, yOffset, halfWidth);

        DrawLabelValue(canvas, GetLabel("ReservationDate", lang),
            ticket.RESERVATION_DATE ?? "-", TicketWidth / 2f, yOffset, halfWidth);

        return yOffset + 60;
    }

    private static float DrawStationInfo(SKCanvas canvas, TicketInfo ticket, string lang, float yOffset)
    {
        yOffset += 10;
        var halfWidth = (TicketWidth - 2 * Padding) / 2;

        // From and To stations
        DrawLabelValue(canvas, GetLabel("From", lang),
            ticket.STATION_FROM ?? "-", Padding + 30, yOffset, halfWidth);

        DrawLabelValue(canvas, GetLabel("To", lang),
            ticket.STATION_TO ?? "-", TicketWidth / 2f, yOffset, halfWidth);

        yOffset += 55;

        // Floor name and Assembly point
        DrawLabelValue(canvas, GetLabel("Floor", lang),
            ticket.FLOOR_NAME ?? "-", Padding + 30, yOffset, halfWidth);

        DrawLabelValue(canvas, GetLabel("AssemblyPoint", lang),
            ticket.ASSEMBLY_POINT_DESC ?? "-", TicketWidth / 2f, yOffset, halfWidth);

        return yOffset + 60;
    }

    private static float DrawSeatInfo(SKCanvas canvas, TicketInfo ticket, string lang, float yOffset)
    {
        yOffset += 10;
        var thirdWidth = (TicketWidth - 2 * Padding) / 3;

        // Seat, Gate, Cart in three columns
        DrawLabelValue(canvas, GetLabel("SeatNo", lang),
            ticket.SEAT_NO ?? "-", Padding + 30, yOffset, thirdWidth);

        DrawLabelValue(canvas, GetLabel("GateNo", lang),
            ticket.GATE_NO ?? "-", Padding + 30 + thirdWidth, yOffset, thirdWidth);

        DrawLabelValue(canvas, GetLabel("CartNo", lang),
            ticket.CART_NO ?? "-", Padding + 30 + 2 * thirdWidth, yOffset, thirdWidth);

        return yOffset + 60;
    }

    private static float DrawPriceSection(SKCanvas canvas, TicketInfo ticket, string lang, float yOffset)
    {
        yOffset += 5;

        // Price background
        var priceRect = new SKRect(Padding + 20, yOffset, TicketWidth - Padding - 20, yOffset + 50);
        using var priceBgPaint = new SKPaint
        {
            Color = new SKColor(0xE8, 0xF5, 0xE9),
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };
        canvas.DrawRoundRect(priceRect, 12, 12, priceBgPaint);

        var priceLabel = GetLabel("Price", lang);
        var priceValue = ticket.priceAmountDesc ?? (ticket.PASSENGER_PRICE == 0
            ? GetLabel("Free", lang)
            : $"{ticket.PASSENGER_PRICE}");

        using var priceLabelPaint = new SKPaint
        {
            Color = TextSecondary,
            IsAntialias = true,
            TextSize = 18,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Normal),
            TextAlign = SKTextAlign.Left
        };
        canvas.DrawText(priceLabel, Padding + 40, yOffset + 33, priceLabelPaint);

        using var priceValuePaint = new SKPaint
        {
            Color = PrimaryColor,
            IsAntialias = true,
            TextSize = 22,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold),
            TextAlign = SKTextAlign.Right
        };
        canvas.DrawText(priceValue, TicketWidth - Padding - 40, yOffset + 33, priceValuePaint);

        return yOffset + 65;
    }

    private static void DrawQrCodeSection(SKCanvas canvas, TicketInfo ticket, float yOffset)
    {
        // Generate QR code from ticket data
        var qrContent = ticket.QR_CODE ?? ticket.BARCODE ?? $"RES:{ticket.RES_NO}";

        byte[]? qrImageBytes = null;
        try
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.M);
            using var qrCode = new PngByteQRCode(qrCodeData);
            qrImageBytes = qrCode.GetGraphic(20,
                HexToRgb(ticket.qrColor ?? "#2D7756"),
                new byte[] { 255, 255, 255 });
        }
        catch
        {
            // If QR generation fails, we skip drawing it
        }

        if (qrImageBytes != null)
        {
            using var qrBitmap = SKBitmap.Decode(qrImageBytes);
            if (qrBitmap != null)
            {
                var qrX = (TicketWidth - QrSize) / 2f;
                var qrY = yOffset + 5;
                var destRect = new SKRect(qrX, qrY, qrX + QrSize, qrY + QrSize);

                // White background for QR
                using var qrBgPaint = new SKPaint
                {
                    Color = SKColors.White,
                    IsAntialias = true,
                    Style = SKPaintStyle.Fill
                };
                var qrBgRect = new SKRect(qrX - 10, qrY - 10, qrX + QrSize + 10, qrY + QrSize + 10);
                canvas.DrawRoundRect(qrBgRect, 12, 12, qrBgPaint);

                // QR border
                using var qrBorderPaint = new SKPaint
                {
                    Color = DividerColor,
                    IsAntialias = true,
                    Style = SKPaintStyle.Stroke,
                    StrokeWidth = 1.5f
                };
                canvas.DrawRoundRect(qrBgRect, 12, 12, qrBorderPaint);

                canvas.DrawBitmap(qrBitmap, destRect);
            }
        }
    }

    private static float DrawDashedDivider(SKCanvas canvas, float yOffset)
    {
        using var dividerPaint = new SKPaint
        {
            Color = DividerColor,
            IsAntialias = true,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1.5f,
            PathEffect = SKPathEffect.CreateDash(new float[] { 8, 6 }, 0)
        };

        canvas.DrawLine(Padding + 30, yOffset, TicketWidth - Padding - 30, yOffset, dividerPaint);

        // Circle cutouts on left and right edges (boarding pass style)
        using var cutoutPaint = new SKPaint
        {
            Color = BackgroundColor,
            IsAntialias = true,
            Style = SKPaintStyle.Fill
        };
        canvas.DrawCircle(Padding, yOffset, 14, cutoutPaint);
        canvas.DrawCircle(TicketWidth - Padding, yOffset, 14, cutoutPaint);

        return yOffset + 10;
    }

    private static void DrawLabelValue(SKCanvas canvas, string label, string value,
        float x, float y, float maxWidth = 0)
    {
        using var labelPaint = new SKPaint
        {
            Color = TextSecondary,
            IsAntialias = true,
            TextSize = 14,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Normal),
            TextAlign = SKTextAlign.Left
        };
        canvas.DrawText(label, x, y + 16, labelPaint);

        using var valuePaint = new SKPaint
        {
            Color = TextPrimary,
            IsAntialias = true,
            TextSize = 20,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold),
            TextAlign = SKTextAlign.Left
        };

        // Truncate if necessary
        var displayValue = value;
        if (maxWidth > 0)
        {
            var actualWidth = valuePaint.MeasureText(value);
            if (actualWidth > maxWidth - 20)
            {
                while (valuePaint.MeasureText(displayValue + "...") > maxWidth - 20 && displayValue.Length > 0)
                {
                    displayValue = displayValue[..^1];
                }
                displayValue += "...";
            }
        }

        canvas.DrawText(displayValue, x, y + 40, valuePaint);
    }

    private static float MeasureText(string text, float textSize)
    {
        using var paint = new SKPaint
        {
            TextSize = textSize,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold)
        };
        return paint.MeasureText(text);
    }

    private static SKColor GetStatusColor(string? qrColor)
    {
        if (string.IsNullOrEmpty(qrColor)) return PendingBg;

        return qrColor.ToLower() switch
        {
            "#772d2d" => CancelledBg,
            "#2d7756" => ActiveBg,
            "#e3dfa1" => PendingBg,
            _ => PendingBg
        };
    }

    private static string GetStatusText(TicketInfo ticket, string lang)
    {
        // Determine status based on RES_STATUS_ID and qrColor
        if (ticket.RES_STATUS_ID == 4 || ticket.RES_STATUS_ID == 5 || ticket.RES_STATUS_ID == 7)
        {
            return lang switch
            {
                "ar" => "ملغي",
                "en" => "Cancelled",
                "fr" => "Annulé",
                "id" => "Dibatalkan",
                "ms" => "Dibatalkan",
                "ur" => "منسوخ",
                "tr" => "İptal Edildi",
                _ => "ملغي"
            };
        }

        if (ticket.RES_STATUS_ID == 3 || ticket.ATTENDANCE_STATE)
        {
            return lang switch
            {
                "ar" => "تم الحضور",
                "en" => "Attended",
                "fr" => "Présent",
                "id" => "Hadir",
                "ms" => "Hadir",
                "ur" => "حاضر",
                "tr" => "Katıldı",
                _ => "تم الحضور"
            };
        }

        if (ticket.qrColor == "#2D7756")
        {
            return lang switch
            {
                "ar" => "نشط",
                "en" => "Active",
                "fr" => "Actif",
                "id" => "Aktif",
                "ms" => "Aktif",
                "ur" => "فعال",
                "tr" => "Aktif",
                _ => "نشط"
            };
        }

        return lang switch
        {
            "ar" => "في الانتظار",
            "en" => "Pending",
            "fr" => "En attente",
            "id" => "Menunggu",
            "ms" => "Menunggu",
            "ur" => "زیر التواء",
            "tr" => "Beklemede",
            _ => "في الانتظار"
        };
    }

    private static byte[] HexToRgb(string hex)
    {
        hex = hex.TrimStart('#');
        if (hex.Length != 6)
            return new byte[] { 0x2D, 0x77, 0x56 }; // default green

        return new byte[]
        {
            Convert.ToByte(hex[..2], 16),
            Convert.ToByte(hex[2..4], 16),
            Convert.ToByte(hex[4..6], 16)
        };
    }

    /// <summary>
    /// Returns localized labels for ticket fields.
    /// </summary>
    private static string GetLabel(string key, string lang)
    {
        var labels = new Dictionary<string, Dictionary<string, string>>
        {
            ["BoardingPass"] = new()
            {
                ["ar"] = "بطاقة الصعود",
                ["en"] = "Boarding Pass",
                ["fr"] = "Carte d'embarquement",
                ["id"] = "Boarding Pass",
                ["ms"] = "Pas Naik",
                ["ur"] = "بورڈنگ پاس",
                ["tr"] = "Biniş Kartı"
            },
            ["PassengerName"] = new()
            {
                ["ar"] = "اسم الراكب",
                ["en"] = "Passenger Name",
                ["fr"] = "Nom du Passager",
                ["id"] = "Nama Penumpang",
                ["ms"] = "Nama Penumpang",
                ["ur"] = "مسافر کا نام",
                ["tr"] = "Yolcu Adı"
            },
            ["PassengerNo"] = new()
            {
                ["ar"] = "رقم الراكب",
                ["en"] = "Passenger No.",
                ["fr"] = "N° Passager",
                ["id"] = "No. Penumpang",
                ["ms"] = "No. Penumpang",
                ["ur"] = "مسافر نمبر",
                ["tr"] = "Yolcu No."
            },
            ["ServiceName"] = new()
            {
                ["ar"] = "اسم الخدمة",
                ["en"] = "Service Name",
                ["fr"] = "Nom du Service",
                ["id"] = "Nama Layanan",
                ["ms"] = "Nama Perkhidmatan",
                ["ur"] = "سروس کا نام",
                ["tr"] = "Hizmet Adı"
            },
            ["TripDate"] = new()
            {
                ["ar"] = "تاريخ الرحلة",
                ["en"] = "Trip Date",
                ["fr"] = "Date du Voyage",
                ["id"] = "Tanggal Perjalanan",
                ["ms"] = "Tarikh Perjalanan",
                ["ur"] = "سفر کی تاریخ",
                ["tr"] = "Yolculuk Tarihi"
            },
            ["TripTime"] = new()
            {
                ["ar"] = "وقت الرحلة",
                ["en"] = "Trip Time",
                ["fr"] = "Heure du Voyage",
                ["id"] = "Waktu Perjalanan",
                ["ms"] = "Masa Perjalanan",
                ["ur"] = "سفر کا وقت",
                ["tr"] = "Yolculuk Saati"
            },
            ["TripType"] = new()
            {
                ["ar"] = "نوع الرحلة",
                ["en"] = "Trip Type",
                ["fr"] = "Type de Voyage",
                ["id"] = "Jenis Perjalanan",
                ["ms"] = "Jenis Perjalanan",
                ["ur"] = "سفر کی قسم",
                ["tr"] = "Yolculuk Türü"
            },
            ["ReservationDate"] = new()
            {
                ["ar"] = "تاريخ الحجز",
                ["en"] = "Reservation Date",
                ["fr"] = "Date de Réservation",
                ["id"] = "Tanggal Reservasi",
                ["ms"] = "Tarikh Tempahan",
                ["ur"] = "بکنگ کی تاریخ",
                ["tr"] = "Rezervasyon Tarihi"
            },
            ["From"] = new()
            {
                ["ar"] = "من",
                ["en"] = "From",
                ["fr"] = "De",
                ["id"] = "Dari",
                ["ms"] = "Dari",
                ["ur"] = "سے",
                ["tr"] = "Nereden"
            },
            ["To"] = new()
            {
                ["ar"] = "إلى",
                ["en"] = "To",
                ["fr"] = "À",
                ["id"] = "Ke",
                ["ms"] = "Ke",
                ["ur"] = "تک",
                ["tr"] = "Nereye"
            },
            ["Floor"] = new()
            {
                ["ar"] = "الطابق",
                ["en"] = "Floor",
                ["fr"] = "Étage",
                ["id"] = "Lantai",
                ["ms"] = "Tingkat",
                ["ur"] = "منزل",
                ["tr"] = "Kat"
            },
            ["AssemblyPoint"] = new()
            {
                ["ar"] = "نقطة التجمع",
                ["en"] = "Assembly Point",
                ["fr"] = "Point de Rassemblement",
                ["id"] = "Titik Kumpul",
                ["ms"] = "Titik Berkumpul",
                ["ur"] = "جمع ہونے کی جگہ",
                ["tr"] = "Toplanma Noktası"
            },
            ["SeatNo"] = new()
            {
                ["ar"] = "رقم المقعد",
                ["en"] = "Seat No.",
                ["fr"] = "N° Siège",
                ["id"] = "No. Kursi",
                ["ms"] = "No. Tempat Duduk",
                ["ur"] = "سیٹ نمبر",
                ["tr"] = "Koltuk No."
            },
            ["GateNo"] = new()
            {
                ["ar"] = "رقم البوابة",
                ["en"] = "Gate No.",
                ["fr"] = "N° Porte",
                ["id"] = "No. Gerbang",
                ["ms"] = "No. Pintu",
                ["ur"] = "گیٹ نمبر",
                ["tr"] = "Kapı No."
            },
            ["CartNo"] = new()
            {
                ["ar"] = "رقم العربة",
                ["en"] = "Cart No.",
                ["fr"] = "N° Chariot",
                ["id"] = "No. Kereta",
                ["ms"] = "No. Kereta",
                ["ur"] = "کارٹ نمبر",
                ["tr"] = "Araç No."
            },
            ["Price"] = new()
            {
                ["ar"] = "السعر",
                ["en"] = "Price",
                ["fr"] = "Prix",
                ["id"] = "Harga",
                ["ms"] = "Harga",
                ["ur"] = "قیمت",
                ["tr"] = "Fiyat"
            },
            ["Free"] = new()
            {
                ["ar"] = "مجاني",
                ["en"] = "Free",
                ["fr"] = "Gratuit",
                ["id"] = "Gratis",
                ["ms"] = "Percuma",
                ["ur"] = "مفت",
                ["tr"] = "Ücretsiz"
            }
        };

        if (labels.TryGetValue(key, out var langDict))
        {
            if (langDict.TryGetValue(lang, out var label))
                return label;

            return langDict.GetValueOrDefault("ar", key);
        }

        return key;
    }
}
