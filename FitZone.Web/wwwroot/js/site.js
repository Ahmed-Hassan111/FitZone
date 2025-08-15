// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Cart functionality
function updateCartItemQuantity(productId, change) {
    $.ajax({
        url: '/Cart/UpdateQuantity',
        type: 'POST',
        data: { productId: productId, change: change },
        success: function (result) {
            if (result.success) {
                // Update the quantity display
                const quantityElement = document.getElementById(`quantity-${productId}`);
                if (quantityElement) {
                    quantityElement.textContent = result.quantity;
                }

                // Update the item total price
                const itemTotalElement = document.getElementById(`item-total-${productId}`);
                if (itemTotalElement) {
                    itemTotalElement.textContent = result.itemTotal.toFixed(2) + ' ج.م';
                }

                // Update the cart total
                const cartTotalElement = document.getElementById('cart-total');
                if (cartTotalElement) {
                    cartTotalElement.textContent = result.cartTotal.toFixed(2) + ' ج.م';
                }

                // If quantity is 0, remove the item
                if (result.quantity === 0) {
                    const itemElement = document.getElementById(`cart-item-${productId}`);
                    if (itemElement) {
                        itemElement.remove();
                    }

                    // If cart is empty, show empty message
                    if (result.cartTotal === 0) {
                        const cartItemsElement = document.getElementById('cart-items');
                        if (cartItemsElement) {
                            cartItemsElement.innerHTML = '<div class="alert alert-info">سلة التسوق فارغة</div>';
                        }
                    }
                }
            }
        }
    });
}

// Product filter functionality
function applyFilter() {
    document.getElementById('filter-form').submit();
}

// Payment method toggle
function togglePaymentFields() {
    const paymentMethod = document.querySelector('input[name="PaymentMethod"]:checked').value;
    const creditCardFields = document.getElementById('credit-card-fields');
    
    if (creditCardFields) {
        if (paymentMethod === 'CreditCard') {
            creditCardFields.classList.remove('d-none');
        } else {
            creditCardFields.classList.add('d-none');
        }
    }
}

// Initialize tooltips and popovers
document.addEventListener('DOMContentLoaded', function () {
    // Initialize tooltips
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl);
    });

    // Initialize popovers
    var popoverTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="popover"]'));
    var popoverList = popoverTriggerList.map(function (popoverTriggerEl) {
        return new bootstrap.Popover(popoverTriggerEl);
    });

    // Initialize payment method toggle
    const paymentMethodRadios = document.querySelectorAll('input[name="PaymentMethod"]');
    if (paymentMethodRadios.length > 0) {
        paymentMethodRadios.forEach(radio => {
            radio.addEventListener('change', togglePaymentFields);
        });
        // Initial toggle
        togglePaymentFields();
    }
});

// Product image preview
function previewImage(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        
        reader.onload = function (e) {
            document.getElementById('image-preview').src = e.target.result;
            document.getElementById('image-preview-container').classList.remove('d-none');
        }
        
        reader.readAsDataURL(input.files[0]);
    }
}